// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Boundary DTOs and adapters between transport payloads and domain values.

namespace Tracciatura.Infrastructure

open Tracciatura.Domain

/// <summary>
/// Represents the raw JSON input contract used at the I/O boundary.
/// Numeric values stay unitless here and are interpreted as millimetres.
/// </summary>
[<CLIMutable>]
type InputDto =
    { Name: string
      OuterDiameter: float
      EdgeClearance: float
      HoleDiameter: float
      Pitch: float
      MajorDiagonal: float
      MinorDiagonal: float
      Pattern: string
      Centering: string
      LimitMode: string
      OuterTubeLimit: float
      InnerTubeLimit: float
      TargetHoleCount: int
      PassLaneX: float
      PassLaneY: float }

[<CLIMutable>]
type HoleDto =
    { Index: int
      Row: int
      Column: int
      X: float
      Y: float }

[<CLIMutable>]
type RowCountDto = { Row: int; Y: float; Count: int }

/// <summary>
/// Represents the JSON report written by the application shell.
/// It can describe either a successful run or a validation failure.
/// </summary>
[<CLIMutable>]
type RunReportDto =
    { IsSuccess: bool
      Summary: string
      Pattern: string
      HoleCount: int
      OuterRadius: float
      UsableRadius: float
      HoleRadius: float
      Pitch: float
      MajorDiagonal: float
      MinorDiagonal: float
      Centering: string
      LimitMode: string
      OuterTubeLimit: float
      InnerTubeLimit: float
      TargetHoleCount: int
      PassLaneX: float
      PassLaneY: float
      RowCounts: RowCountDto array
      Holes: HoleDto array
      Errors: string array }

/// <summary>
/// Converts raw transport contracts into typed domain values and back.
/// Keep these adapters small so the pure domain remains independent from JSON shape.
/// </summary>
module Contracts =

    let private defaultString fallback value =
        if System.String.IsNullOrWhiteSpace value then
            fallback
        else
            value

    /// <summary>
    /// Converts a raw DTO into a domain input.
    /// </summary>
    let toDomainInput (dto: InputDto) : DomainInput =
        let defaults = DomainDefaults.input

        { Name = dto.Name
          OuterDiameter = dto.OuterDiameter
          EdgeClearance = dto.EdgeClearance
          HoleDiameter = dto.HoleDiameter
          Pitch = dto.Pitch
          MajorDiagonal = dto.MajorDiagonal
          MinorDiagonal = dto.MinorDiagonal
          Pattern = defaultString defaults.Pattern dto.Pattern
          Centering = defaultString defaults.Centering dto.Centering
          LimitMode = defaultString defaults.LimitMode dto.LimitMode
          OuterTubeLimit = dto.OuterTubeLimit
          InnerTubeLimit = dto.InnerTubeLimit
          TargetHoleCount = dto.TargetHoleCount
          PassLaneX = dto.PassLaneX
          PassLaneY = dto.PassLaneY }

    let private toHoleDto (hole: HolePosition) : HoleDto =
        { Index = hole.Index
          Row = hole.Row
          Column = hole.Column
          X = hole.X
          Y = hole.Y }

    let private toRowCountDto (rowCount: RowCount) : RowCountDto =
        { Row = rowCount.Row
          Y = rowCount.Y
          Count = rowCount.Count }

    /// <summary>
    /// Converts a successful domain result into a serializable report.
    /// </summary>
    let ofSuccess (result: DomainResult) : RunReportDto =
        { IsSuccess = true
          Summary = result.Summary
          Pattern = result.Pattern.DisplayName
          HoleCount = result.Holes.Length
          OuterRadius = result.OuterRadius
          UsableRadius = result.UsableRadius
          HoleRadius = result.HoleRadius
          Pitch = result.Pitch
          MajorDiagonal = result.MajorDiagonal
          MinorDiagonal = result.MinorDiagonal
          Centering = result.Centering.DisplayName
          LimitMode = result.LimitMode.DisplayName
          OuterTubeLimit = result.OuterTubeLimit
          InnerTubeLimit = result.InnerTubeLimit
          TargetHoleCount = result.TargetHoleCount |> Option.defaultValue 0
          PassLaneX = result.PassLaneX
          PassLaneY = result.PassLaneY
          RowCounts = result.RowCounts |> List.map toRowCountDto |> List.toArray
          Holes = result.Holes |> List.map toHoleDto |> List.toArray
          Errors = [||] }

    /// <summary>
    /// Converts domain validation errors into a serializable failure report.
    /// </summary>
    let ofFailure (errors: DomainError list) : RunReportDto =
        // Preserve every error so callers can fix all invalid fields in one pass.
        { IsSuccess = false
          Summary = "Input validation failed."
          Pattern = ""
          HoleCount = 0
          OuterRadius = 0.0
          UsableRadius = 0.0
          HoleRadius = 0.0
          Pitch = 0.0
          MajorDiagonal = 0.0
          MinorDiagonal = 0.0
          Centering = ""
          LimitMode = ""
          OuterTubeLimit = 0.0
          InnerTubeLimit = 0.0
          TargetHoleCount = 0
          PassLaneX = 0.0
          PassLaneY = 0.0
          RowCounts = [||]
          Holes = [||]
          Errors = errors |> List.map DomainMessages.errorText |> List.toArray }
