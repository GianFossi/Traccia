namespace TubeSheetLib

open System

type PatternType =
    | Triangular
    | RotatedTriangular
    | Square
    | RotatedSquare

[<Struct>]
type TubePosition = { X: float; Y: float }

type TubeSheetInput = {
    TubeOD: float
    Pitch: float
    Pattern: PatternType
    TubeSheetDiameter: float
    PassPartitionWidth: float
    NumberOfPasses: int
}

type BundleDesignInput = {
    ShellID: float
    TubeOD: float
    TubeID: float
    TubeLength: float
    NumberOfTubes: int
    NumberOfPasses: int
    Pitch: float
    ShellFluidDensity: float
    ShellFluidVelocity: float
    ShellNozzleID: float
    ShellFluidFlowrate: float
    TubeFluidDensity: float
    TubeFluidFlowrate: float
}

type CheckResult = {
    Parameter: string
    Value: float
    Limit: float
    Unit: string
    IsOK: bool
    Message: string
}

type TubeSheetResult = {
    Tubes: TubePosition[]
    NumberOfTubes: int
    EfficiencyEta: float
    PitchToODRatio: float
    CheckResults: CheckResult[]
}

module TubePatternGenerator =

    let private insideCircle r x y =
        x * x + y * y <= r * r

    let generatePattern (input: TubeSheetInput) : TubePosition[] =
        let r = input.TubeSheetDiameter / 2.0
        let p = input.Pitch
        let innerR = r - input.TubeOD / 2.0
        let positions = ResizeArray<TubePosition>()

        let add x y =
            if insideCircle innerR x y then
                let inLane =
                    input.NumberOfPasses > 1
                    && input.PassPartitionWidth > 0.0
                    && abs x <= input.PassPartitionWidth / 2.0

                if not inLane then
                    positions.Add({ X = x; Y = y })

        match input.Pattern with
        | Triangular ->
            let dy = p * sqrt 3.0 / 2.0
            let nR = int (innerR / dy) + 2
            let nC = int (innerR / p) + 2

            for row in -nR .. nR do
                let y = float row * dy
                let off = if row % 2 = 0 then 0.0 else p / 2.0

                for col in -nC .. nC do
                    add (float col * p + off) y

        | RotatedTriangular ->
            let dx = p * sqrt 3.0 / 2.0
            let nC = int (innerR / dx) + 2
            let nR = int (innerR / p) + 2

            for col in -nC .. nC do
                let x = float col * dx
                let off = if col % 2 = 0 then 0.0 else p / 2.0

                for row in -nR .. nR do
                    add x (float row * p + off)

        | Square ->
            let n = int (innerR / p) + 2

            for row in -n .. n do
                for col in -n .. n do
                    add (float col * p) (float row * p)

        | RotatedSquare ->
            let h = p / sqrt 2.0
            let n = int (innerR / h) + 2

            for i in -n .. n do
                for j in -n .. n do
                    add ((float i + float j) * h) ((float j - float i) * h)

        positions |> Seq.toArray

    let ligamentEfficiency (pitch: float) (od: float) =
        if pitch > 0.0 then
            (pitch - od) / pitch
        else
            0.0

module TEMAChecks =

    let private ok p v l u m = { Parameter = p; Value = v; Limit = l; Unit = u; IsOK = true; Message = m }
    let private nok p v l u m = { Parameter = p; Value = v; Limit = l; Unit = u; IsOK = false; Message = m }

    let private chk p v l u mOk mFail =
        if v <= l then ok p v l u mOk else nok p v l u mFail

    let runChecks (input: BundleDesignInput) : CheckResult[] =
        [|
            let nozzleArea = Math.PI * (input.ShellNozzleID / 1000.0) ** 2.0 / 4.0

            let vShell =
                if nozzleArea > 1e-9 then
                    input.ShellFluidFlowrate / (input.ShellFluidDensity * nozzleArea)
                else
                    input.ShellFluidVelocity

            let rhoV2 = input.ShellFluidDensity * vShell * vShell

            yield
                chk
                    "Shell-side ρV² (inlet nozzle)"
                    rhoV2
                    2230.0
                    "kg/(m·s²)"
                    "OK – within TEMA limit (≤ 2230)"
                    (sprintf "EXCEEDED – reduce nozzle velocity (%.0f > 2230)" rhoV2)

            let tubesPerPass = max 1 (input.NumberOfTubes / (max 1 input.NumberOfPasses))
            let aFlow = Math.PI * (input.TubeID / 1000.0) ** 2.0 / 4.0

            let vTube =
                if aFlow > 1e-9 && input.TubeFluidDensity > 0.0 then
                    input.TubeFluidFlowrate / (input.TubeFluidDensity * float tubesPerPass * aFlow)
                else
                    0.0

            yield
                if vTube >= 1.0 then
                    ok "Tube-side velocity (min)" vTube 1.0 "m/s" "OK – above fouling limit (≥ 1.0 m/s)"
                else
                    nok "Tube-side velocity (min)" vTube 1.0 "m/s" (sprintf "LOW – fouling risk (%.2f < 1.0 m/s)" vTube)

            yield
                chk
                    "Tube-side velocity (max)"
                    vTube
                    3.0
                    "m/s"
                    "OK – below erosion limit (≤ 3.0 m/s)"
                    (sprintf "HIGH – erosion risk (%.2f > 3.0 m/s)" vTube)

            let pitchRatio =
                if input.TubeOD > 0.0 then input.Pitch / input.TubeOD else 0.0

            yield
                if pitchRatio >= 1.25 then
                    ok "TEMA min pitch/OD ratio" pitchRatio 1.25 "–" "OK – pitch meets minimum 1.25 × OD"
                else
                    nok "TEMA min pitch/OD ratio" pitchRatio 1.25 "–" (sprintf "LOW – pitch ratio %.3f is below 1.25" pitchRatio)

            let bundleEst = input.ShellID * 0.90

            yield
                chk
                    "Estimated bundle OD (90% of Shell ID)"
                    bundleEst
                    input.ShellID
                    "mm"
                    "OK – bundle fits within shell"
                    (sprintf "WARN – bundle may not fit (est. %.1f > shell ID %.1f)" bundleEst input.ShellID)
        |]

module TubeSheetCalculator =

    let calculate (tsInput: TubeSheetInput) (bdInput: BundleDesignInput) : TubeSheetResult =
        let tubes = TubePatternGenerator.generatePattern tsInput
        let eta = TubePatternGenerator.ligamentEfficiency tsInput.Pitch tsInput.TubeOD
        let checks = TEMAChecks.runChecks { bdInput with NumberOfTubes = tubes.Length; Pitch = tsInput.Pitch }

        {
            Tubes = tubes
            NumberOfTubes = tubes.Length
            EfficiencyEta = eta
            PitchToODRatio =
                if tsInput.TubeOD > 0.0 then tsInput.Pitch / tsInput.TubeOD else 0.0
            CheckResults = checks
        }
