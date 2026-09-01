namespace Tracciatura.Domain

open System
open System.Globalization

/// <summary>
/// Holds the pure/stateless tubesheet layout pipeline.
/// </summary>
module Pipeline =

    let private tryParsePattern (value: string) : LayoutPattern option =
        if String.IsNullOrWhiteSpace value then
            Some LayoutPattern.Tema30
        else
            let normalized = value.Trim().ToLowerInvariant().Replace("°", "").Replace(" ", "")

            match normalized with
            | "tema30"
            | "30"
            | "triangular"
            | "triangle"
            | "triangolare" -> Some LayoutPattern.Tema30
            | "tema60"
            | "60" -> Some LayoutPattern.Tema60
            | "tema45"
            | "45" -> Some LayoutPattern.Tema45
            | "tema90"
            | "90"
            | "square" -> Some LayoutPattern.Tema90
            | "diamond"
            | "diamante" -> Some LayoutPattern.Diamond
            | _ -> None

    let private tryParseCentering (value: string) : CenteringMode option =
        if String.IsNullOrWhiteSpace value then
            Some CenteringMode.TubeCenter
        else
            match value.Trim().ToLowerInvariant().Replace(" ", "") with
            | "tubecenter"
            | "tube"
            | "center"
            | "centro" -> Some CenteringMode.TubeCenter
            | "patterncentroid"
            | "centroid"
            | "baricentro" -> Some CenteringMode.PatternCentroid
            | _ -> None

    let private tryParseLimitMode (value: string) : LimitMode option =
        if String.IsNullOrWhiteSpace value then
            Some LimitMode.OuterTubeLimit
        else
            match value.Trim().ToLowerInvariant().Replace(" ", "") with
            | "outertubelimit"
            | "otl"
            | "limit" -> Some LimitMode.OuterTubeLimit
            | "tubecount"
            | "count"
            | "number" -> Some LimitMode.TubeCount
            | "outertubelimitandtubecount"
            | "both"
            | "entrambi" -> Some LimitMode.OuterTubeLimitAndTubeCount
            | _ -> None

    let private isDiamond value =
        match tryParsePattern value with
        | Some LayoutPattern.Diamond -> true
        | _ -> false

    /// <summary>
    /// Validates domain input before any layout point is generated.
    /// </summary>
    let validate (input: DomainInput) : Result<DomainInput, DomainError list> =
        let errors =
            [ if String.IsNullOrWhiteSpace input.Name then
                  yield EmptyName

              if input.OuterDiameter <= 0.0 then
                  yield NonPositiveLength("Outer diameter", input.OuterDiameter)

              if input.EdgeClearance < 0.0 then
                  yield NegativeEdgeClearance input.EdgeClearance

              if input.PassLaneX < 0.0 then
                  yield NegativePassLane("Pass lane X", input.PassLaneX)

              if input.PassLaneY < 0.0 then
                  yield NegativePassLane("Pass lane Y", input.PassLaneY)

              if input.OuterTubeLimit < 0.0 then
                  yield NegativeLimitDiameter("Outer tube limit", input.OuterTubeLimit)

              if input.InnerTubeLimit < 0.0 then
                  yield NegativeLimitDiameter("Inner tube limit", input.InnerTubeLimit)

              if input.HoleDiameter <= 0.0 then
                  yield NonPositiveLength("Hole diameter", input.HoleDiameter)

              if input.Pitch <= 0.0 then
                  yield NonPositiveLength("Pitch", input.Pitch)

              if
                  input.Pitch > 0.0
                  && input.HoleDiameter > 0.0
                  && input.Pitch < input.HoleDiameter
              then
                  yield PitchSmallerThanHole(input.Pitch, input.HoleDiameter)

              if input.OuterDiameter > 0.0 && input.HoleDiameter > 0.0 then
                  let usableRadius =
                      let outerLimit =
                          if input.OuterTubeLimit > 0.0 then
                              input.OuterTubeLimit
                          else
                              input.OuterDiameter - 2.0 * input.EdgeClearance

                      (outerLimit - input.HoleDiameter) / 2.0

                  if usableRadius < 0.0 then
                      yield
                          NoUsableRadius(
                              input.OuterDiameter,
                              input.EdgeClearance,
                              input.HoleDiameter
                          )

              if isDiamond input.Pattern then
                  if input.MajorDiagonal <= 0.0 then
                      yield MissingDiamondDiagonal("Major diagonal", input.MajorDiagonal)

                  if input.MinorDiagonal <= 0.0 then
                      yield MissingDiamondDiagonal("Minor diagonal", input.MinorDiagonal)

                  if
                      input.MajorDiagonal > 0.0
                      && input.MinorDiagonal > 0.0
                      && input.HoleDiameter > 0.0
                      && (input.MajorDiagonal <= input.HoleDiameter
                          || input.MinorDiagonal <= input.HoleDiameter)
                  then
                      yield
                          DiamondTooSmall(
                              input.MajorDiagonal,
                              input.MinorDiagonal,
                              input.HoleDiameter
                          )

              match tryParseLimitMode input.LimitMode with
              | Some LimitMode.TubeCount
              | Some LimitMode.OuterTubeLimitAndTubeCount when input.TargetHoleCount <= 0 ->
                  yield NonPositiveTargetHoleCount input.TargetHoleCount
              | _ -> ()

              if tryParsePattern input.Pattern |> Option.isNone then
                  yield UnsupportedPattern input.Pattern

              if tryParseCentering input.Centering |> Option.isNone then
                  yield UnsupportedCentering input.Centering

              if tryParseLimitMode input.LimitMode |> Option.isNone then
                  yield UnsupportedLimitMode input.LimitMode ]

        if List.isEmpty errors then Ok input else Error errors

    /// <summary>
    /// Builds the normalized geometry used by the generator.
    /// </summary>
    let stepA (input: DomainInput) : StepAResult =
        let pattern =
            tryParsePattern input.Pattern |> Option.defaultValue LayoutPattern.Tema30

        let centering =
            tryParseCentering input.Centering
            |> Option.defaultValue CenteringMode.TubeCenter

        let limitMode =
            tryParseLimitMode input.LimitMode
            |> Option.defaultValue LimitMode.OuterTubeLimit

        let holeRadius = input.HoleDiameter / 2.0

        let requestedOuterLimit =
            if input.OuterTubeLimit > 0.0 then
                Some input.OuterTubeLimit
            elif input.OuterDiameter > 0.0 then
                Some(input.OuterDiameter - 2.0 * input.EdgeClearance)
            else
                None

        let gridStepX, gridStepY =
            match pattern with
            | LayoutPattern.Tema30 -> input.Pitch, input.Pitch * sqrt 3.0 / 2.0
            | LayoutPattern.Tema60 -> input.Pitch * sqrt 3.0, input.Pitch / 2.0
            | LayoutPattern.Tema90 -> input.Pitch, input.Pitch
            | LayoutPattern.Tema45 -> input.Pitch * sqrt 2.0, input.Pitch * sqrt 2.0 / 2.0
            | LayoutPattern.Diamond -> input.MajorDiagonal, input.MinorDiagonal / 2.0

        let generationRadius =
            match limitMode, requestedOuterLimit with
            | LimitMode.TubeCount, _ ->
                let count = max input.TargetHoleCount 100 |> float
                max gridStepX gridStepY * (sqrt count + 3.0)
            | _, Some limit -> (limit - input.HoleDiameter) / 2.0
            | _, None ->
                let count = max input.TargetHoleCount 100 |> float
                max gridStepX gridStepY * (sqrt count + 3.0)

        { NormalizedName = input.Name.Trim()
          OuterRadius = input.OuterDiameter / 2.0
          UsableRadius = generationRadius
          HoleRadius = holeRadius
          Pitch = input.Pitch
          MajorDiagonal = input.MajorDiagonal
          MinorDiagonal = input.MinorDiagonal
          Pattern = pattern
          Centering = centering
          LimitMode = limitMode
          OuterTubeLimit = requestedOuterLimit
          InnerTubeLimit = input.InnerTubeLimit
          TargetHoleCount =
            if input.TargetHoleCount > 0 then
                Some input.TargetHoleCount
            else
                None
          PassLaneX = input.PassLaneX
          PassLaneY = input.PassLaneY
          GridStepX = gridStepX
          GridStepY = gridStepY
          GenerationRadius = generationRadius }

    let private withinRadius radius x y = x * x + y * y <= radius * radius + 1e-9

    let private withinDiamond (geometry: StepAResult) x y =
        if geometry.Pattern <> LayoutPattern.Diamond then
            true
        else
            let halfMajor = geometry.MajorDiagonal / 2.0 - geometry.HoleRadius
            let halfMinor = geometry.MinorDiagonal / 2.0 - geometry.HoleRadius

            abs x / halfMajor + abs y / halfMinor <= 1.0 + 1e-9

    let private passesFreeLanes (geometry: StepAResult) x y =
        let clearsX = geometry.PassLaneX <= 0.0 || abs y >= geometry.PassLaneX / 2.0 - 1e-9
        let clearsY = geometry.PassLaneY <= 0.0 || abs x >= geometry.PassLaneY / 2.0 - 1e-9

        clearsX && clearsY

    let private outsideInnerLimit (geometry: StepAResult) x y =
        if geometry.InnerTubeLimit <= 0.0 then
            true
        else
            let minRadius = geometry.InnerTubeLimit / 2.0 + geometry.HoleRadius
            sqrt (x * x + y * y) >= minRadius - 1e-9

    let private generateGrid (geometry: StepAResult) =
        let rowLimit = int (ceil (geometry.GenerationRadius / geometry.GridStepY)) + 5
        let columnLimit = int (ceil (geometry.GenerationRadius / geometry.GridStepX)) + 5

        [ for row in -rowLimit .. rowLimit do
              for column in -columnLimit .. columnLimit do
                  let rowOffset =
                      match geometry.Pattern, geometry.Centering with
                      | LayoutPattern.Tema90, CenteringMode.TubeCenter -> 0.0
                      | LayoutPattern.Tema90, CenteringMode.PatternCentroid ->
                          geometry.GridStepX / 2.0
                      | _, CenteringMode.TubeCenter ->
                          if abs row % 2 = 0 then 0.0 else geometry.GridStepX / 2.0
                      | _, CenteringMode.PatternCentroid ->
                          if abs row % 2 = 0 then geometry.GridStepX / 2.0 else 0.0

                  let x = float column * geometry.GridStepX + rowOffset

                  let y =
                      match geometry.Pattern, geometry.Centering with
                      | LayoutPattern.Tema90, CenteringMode.PatternCentroid ->
                          (float row + 0.5) * geometry.GridStepY
                      | _ -> float row * geometry.GridStepY

                  if
                      withinRadius geometry.GenerationRadius x y
                      && outsideInnerLimit geometry x y
                      && passesFreeLanes geometry x y
                      && withinDiamond geometry x y
                  then
                      yield row, column, x, y ]

    let private radialDistance (_, _, x, y) = sqrt (x * x + y * y)

    let private trimToTarget (geometry: StepAResult) holes =
        match geometry.LimitMode, geometry.TargetHoleCount with
        | LimitMode.TubeCount, Some count
        | LimitMode.OuterTubeLimitAndTubeCount, Some count -> holes |> List.truncate count
        | _ -> holes

    let private calculateOuterLimit (geometry: StepAResult) holes =
        match geometry.OuterTubeLimit with
        | Some value when geometry.LimitMode <> LimitMode.TubeCount -> value
        | _ ->
            holes
            |> List.map (fun hole -> sqrt (hole.X * hole.X + hole.Y * hole.Y))
            |> function
                | [] -> 0.0
                | distances -> 2.0 * List.max distances + 2.0 * geometry.HoleRadius

    let private calculateInnerLimit (geometry: StepAResult) holes =
        if geometry.InnerTubeLimit > 0.0 then
            geometry.InnerTubeLimit
        else
            holes
            |> List.map (fun hole -> sqrt (hole.X * hole.X + hole.Y * hole.Y))
            |> List.filter (fun distance -> distance > geometry.HoleRadius + 1e-9)
            |> function
                | [] -> 0.0
                | distances -> max 0.0 (2.0 * List.min distances - 2.0 * geometry.HoleRadius)

    let private rowCounts (holes: HolePosition list) : RowCount list =
        holes
        |> List.groupBy _.Row
        |> List.map (fun (row, rowHoles) ->
            ({ Row = row
               Y = rowHoles |> List.averageBy _.Y
               Count = rowHoles.Length }
            : RowCount))
        |> List.sortByDescending _.Y

    /// <summary>
    /// Generates every hole centre that fits inside the usable tubesheet radius.
    /// </summary>
    let stepB (stepAResult: StepAResult) : StepBResult =
        let rawHoles =
            generateGrid stepAResult
            |> List.sortBy radialDistance
            |> trimToTarget stepAResult

        let holes =
            rawHoles
            |> List.sortBy (fun (row, column, _, _) -> row, column)
            |> List.mapi (fun index (row, column, x, y) ->
                let hole: HolePosition =
                    { Index = index + 1
                      Row = row
                      Column = column
                      X = x
                      Y = y }

                hole)

        ({ NormalizedName = stepAResult.NormalizedName
           OuterRadius = stepAResult.OuterRadius
           UsableRadius = stepAResult.GenerationRadius
           HoleRadius = stepAResult.HoleRadius
           Pitch = stepAResult.Pitch
           MajorDiagonal = stepAResult.MajorDiagonal
           MinorDiagonal = stepAResult.MinorDiagonal
           Pattern = stepAResult.Pattern
           Centering = stepAResult.Centering
           LimitMode = stepAResult.LimitMode
           OuterTubeLimit = Some(calculateOuterLimit stepAResult holes)
           InnerTubeLimit = calculateInnerLimit stepAResult holes
           TargetHoleCount = stepAResult.TargetHoleCount
           PassLaneX = stepAResult.PassLaneX
           PassLaneY = stepAResult.PassLaneY
           RowCounts = rowCounts holes
           Holes = holes }
        : StepBResult)

    /// <summary>
    /// Converts the generated layout into the final domain result.
    /// </summary>
    let finalize (stepBResult: StepBResult) : DomainResult =
        let summary =
            String.Format(
                CultureInfo.InvariantCulture,
                "Tubesheet '{0}': {1} {2} holes, pitch {3:F3} mm, usable radius {4:F3} mm.",
                stepBResult.NormalizedName,
                stepBResult.Holes.Length,
                stepBResult.Pattern.DisplayName.ToLowerInvariant(),
                stepBResult.Pitch,
                stepBResult.UsableRadius
            )

        { Summary = summary
          OuterRadius = stepBResult.OuterRadius
          UsableRadius = stepBResult.UsableRadius
          HoleRadius = stepBResult.HoleRadius
          Pitch = stepBResult.Pitch
          MajorDiagonal = stepBResult.MajorDiagonal
          MinorDiagonal = stepBResult.MinorDiagonal
          Pattern = stepBResult.Pattern
          Centering = stepBResult.Centering
          LimitMode = stepBResult.LimitMode
          OuterTubeLimit = stepBResult.OuterTubeLimit |> Option.defaultValue 0.0
          InnerTubeLimit = stepBResult.InnerTubeLimit
          TargetHoleCount = stepBResult.TargetHoleCount
          PassLaneX = stepBResult.PassLaneX
          PassLaneY = stepBResult.PassLaneY
          RowCounts = stepBResult.RowCounts
          Holes = stepBResult.Holes }

    /// <summary>
    /// Runs the whole pure pipeline from validated input to final result.
    /// </summary>
    let run (input: DomainInput) : Result<DomainResult, DomainError list> =
        validate input |> Result.map stepA |> Result.map stepB |> Result.map finalize
