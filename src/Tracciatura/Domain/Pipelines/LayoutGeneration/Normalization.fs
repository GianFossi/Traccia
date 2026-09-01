// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Normalization step for tubesheet layout geometry and workflow options.

namespace Tracciatura.Domain

module LayoutGenerationNormalization =

    let stepA (input: DomainInput) : StepAResult =
        let pattern =
            LayoutGenerationParsing.tryParsePattern input.Pattern
            |> Option.defaultValue LayoutPattern.Tema30

        let centering =
            LayoutGenerationParsing.tryParseCentering input.Centering
            |> Option.defaultValue CenteringMode.TubeCenter

        let limitMode =
            LayoutGenerationParsing.tryParseLimitMode input.LimitMode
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
