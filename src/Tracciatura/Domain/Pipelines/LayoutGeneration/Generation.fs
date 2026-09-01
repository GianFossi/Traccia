// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Hole generation, filtering, radial trimming and row-count calculation.

namespace Tracciatura.Domain

module LayoutGeneration =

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
