// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Validation step for tubesheet layout workflow input.

namespace Tracciatura.Domain

open System

module LayoutGenerationValidation =

    // General validation building blocks.
    module General =

        let requireNotBlank error value =
            if String.IsNullOrWhiteSpace value then [ error ] else []

        let requirePositive error value =
            if value <= 0.0 then [ error value ] else []

        let requireNonNegative error value =
            if value < 0.0 then [ error value ] else []

        let requireParsed error parser value =
            if parser value |> Option.isNone then
                [ error value ]
            else
                []

    // Tubesheet-layout-specific validation rules.
    module DomainSpecific =

        let validateGeometry (input: DomainInput) =
            [ yield! General.requireNotBlank EmptyName input.Name
              yield!
                  General.requirePositive
                      (fun value -> NonPositiveLength("Outer diameter", value))
                      input.OuterDiameter
              yield! General.requireNonNegative NegativeEdgeClearance input.EdgeClearance
              yield!
                  General.requireNonNegative
                      (fun value -> NegativePassLane("Pass lane X", value))
                      input.PassLaneX
              yield!
                  General.requireNonNegative
                      (fun value -> NegativePassLane("Pass lane Y", value))
                      input.PassLaneY
              yield!
                  General.requireNonNegative
                      (fun value -> NegativeLimitDiameter("Outer tube limit", value))
                      input.OuterTubeLimit
              yield!
                  General.requireNonNegative
                      (fun value -> NegativeLimitDiameter("Inner tube limit", value))
                      input.InnerTubeLimit
              yield!
                  General.requirePositive
                      (fun value -> NonPositiveLength("Hole diameter", value))
                      input.HoleDiameter
              yield!
                  General.requirePositive
                      (fun value -> NonPositiveLength("Pitch", value))
                      input.Pitch

              if
                  input.Pitch > 0.0
                  && input.HoleDiameter > 0.0
                  && input.Pitch < input.HoleDiameter
              then
                  yield PitchSmallerThanHole(input.Pitch, input.HoleDiameter)

              if input.OuterDiameter > 0.0 && input.HoleDiameter > 0.0 then
                  let outerLimit =
                      if input.OuterTubeLimit > 0.0 then
                          input.OuterTubeLimit
                      else
                          input.OuterDiameter - 2.0 * input.EdgeClearance

                  let usableRadius = (outerLimit - input.HoleDiameter) / 2.0

                  if usableRadius < 0.0 then
                      yield
                          NoUsableRadius(
                              input.OuterDiameter,
                              input.EdgeClearance,
                              input.HoleDiameter
                          ) ]

        let validateDiamond (input: DomainInput) =
            [ if LayoutGenerationParsing.isDiamond input.Pattern then
                  yield!
                      General.requirePositive
                          (fun value -> MissingDiamondDiagonal("Major diagonal", value))
                          input.MajorDiagonal

                  yield!
                      General.requirePositive
                          (fun value -> MissingDiamondDiagonal("Minor diagonal", value))
                          input.MinorDiagonal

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
                          ) ]

        let validateWorkflow (input: DomainInput) =
            [ match LayoutGenerationParsing.tryParseLimitMode input.LimitMode with
              | Some LimitMode.TubeCount
              | Some LimitMode.OuterTubeLimitAndTubeCount when input.TargetHoleCount <= 0 ->
                  yield NonPositiveTargetHoleCount input.TargetHoleCount
              | _ -> ()

              yield!
                  General.requireParsed
                      UnsupportedPattern
                      LayoutGenerationParsing.tryParsePattern
                      input.Pattern
              yield!
                  General.requireParsed
                      UnsupportedCentering
                      LayoutGenerationParsing.tryParseCentering
                      input.Centering
              yield!
                  General.requireParsed
                      UnsupportedLimitMode
                      LayoutGenerationParsing.tryParseLimitMode
                      input.LimitMode ]

    // Composition of the general and domain-specific rules.
    let validate (input: DomainInput) : Result<DomainInput, DomainError list> =
        let errors =
            [ yield! DomainSpecific.validateGeometry input
              yield! DomainSpecific.validateDiamond input
              yield! DomainSpecific.validateWorkflow input ]

        if List.isEmpty errors then Ok input else Error errors
