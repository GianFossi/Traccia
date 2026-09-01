// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Public calculation pipeline for the tubesheet layout DLL.

namespace Tracciatura.Domain

open System.Globalization

/// <summary>
/// Holds the pure/stateless tubesheet layout pipeline exposed to the DLL facade.
/// </summary>
module Pipeline =

    let validate = LayoutGenerationValidation.validate

    let stepA = LayoutGenerationNormalization.stepA

    let stepB = LayoutGeneration.stepB

    /// <summary>
    /// Converts the generated layout into the final domain result.
    /// </summary>
    let finalize (stepBResult: StepBResult) : DomainResult =
        let summary =
            System.String.Format(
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
