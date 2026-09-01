// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: C#-callable facade for domain defaults, workflow execution and DXF text output.

namespace Tracciatura.Infrastructure

open Tracciatura.Domain
open Tracciatura.Infrastructure.Dxf

/// <summary>
/// One generated hole centre in a C#-friendly shape.
/// </summary>
type HolePositionResult =
    { Index: int
      Row: int
      Column: int
      X: float
      Y: float }

type RowCountResult = { Row: int; Y: float; Count: int }

/// <summary>
/// The outcome of one layout run, in a shape a C# caller can consume directly.
/// </summary>
type TubesheetLayoutResult =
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
      RowCounts: RowCountResult array
      Holes: HolePositionResult array
      DxfText: string
      Errors: string array }

/// <summary>
/// The calculation and DXF export surface offered to callers outside F#.
/// </summary>
module DomainApi =

    /// <summary>
    /// Returns domain-owned defaults, options and paths for C# callers.
    /// </summary>
    [<CompiledName("GetDefaultConfiguration")>]
    let getDefaultConfiguration () : DomainConfiguration = DomainDefaults.configuration

    let private toHoleResult (hole: HolePosition) : HolePositionResult =
        { Index = hole.Index
          Row = hole.Row
          Column = hole.Column
          X = hole.X
          Y = hole.Y }

    let private toRowCountResult (rowCount: RowCount) : RowCountResult =
        { Row = rowCount.Row
          Y = rowCount.Y
          Count = rowCount.Count }

    let private toResult (result: DomainResult) : TubesheetLayoutResult =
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
          RowCounts = result.RowCounts |> List.map toRowCountResult |> List.toArray
          Holes = result.Holes |> List.map toHoleResult |> List.toArray
          DxfText = Writer.build result
          Errors = [||] }

    let private failure (errors: DomainError list) : TubesheetLayoutResult =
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
          DxfText = ""
          Errors = errors |> List.map DomainMessages.errorText |> List.toArray }

    [<CompiledName("RunWorkflow")>]
    let runWorkflow (input: DomainInput) : TubesheetLayoutResult =
        match Pipeline.run input with
        | Ok result -> toResult result
        | Error errors -> failure errors

    /// <summary>
    /// Runs the tubesheet layout pipeline and returns both coordinates and DXF text.
    /// </summary>
    [<CompiledName("Run")>]
    let run
        (name: string)
        (outerDiameter: float)
        (edgeClearance: float)
        (holeDiameter: float)
        (pitch: float)
        (majorDiagonal: float)
        (minorDiagonal: float)
        (pattern: string)
        : TubesheetLayoutResult =
        let defaults = DomainDefaults.input

        let input: DomainInput =
            { Name = name
              OuterDiameter = outerDiameter
              EdgeClearance = edgeClearance
              HoleDiameter = holeDiameter
              Pitch = pitch
              MajorDiagonal = majorDiagonal
              MinorDiagonal = minorDiagonal
              Pattern = pattern
              Centering = defaults.Centering
              LimitMode = defaults.LimitMode
              OuterTubeLimit = defaults.OuterTubeLimit
              InnerTubeLimit = defaults.InnerTubeLimit
              TargetHoleCount = defaults.TargetHoleCount
              PassLaneX = defaults.PassLaneX
              PassLaneY = defaults.PassLaneY }

        runWorkflow input
