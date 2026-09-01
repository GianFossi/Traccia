// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Domain-owned default geometry, procedure options and file paths.

namespace Tracciatura.Domain

/// <summary>
/// Procedure and calculation options for the tubesheet layout workflow.
/// </summary>
[<CLIMutable>]
type ProcedureOptions =
    { Pattern: string
      RunOnExport: bool
      WriteReport: bool
      WriteDrawing: bool }

/// <summary>
/// Relative paths used by the default command-line and application workflow.
/// </summary>
[<CLIMutable>]
type DomainPaths =
    { InputPath: string
      OutputPath: string
      DrawingPath: string
      LogPath: string
      ConfigurationPath: string }

/// <summary>
/// Domain-owned defaults, procedure options and paths.
/// </summary>
[<CLIMutable>]
type DomainConfiguration =
    { Defaults: DomainInput
      Options: ProcedureOptions
      Paths: DomainPaths }

/// <summary>
/// Provides the default values for this specific domain.
/// </summary>
module DomainDefaults =

    let options =
        { Pattern = "TEMA 30"
          RunOnExport = true
          WriteReport = true
          WriteDrawing = true }

    let input =
        { Name = "Tubesheet T-101"
          OuterDiameter = 600.0
          EdgeClearance = 20.0
          HoleDiameter = 19.05
          Pitch = 25.4
          MajorDiagonal = 420.0
          MinorDiagonal = 260.0
          Pattern = options.Pattern
          Centering = "TubeCenter"
          LimitMode = "OuterTubeLimit"
          OuterTubeLimit = 0.0
          InnerTubeLimit = 0.0
          TargetHoleCount = 0
          PassLaneX = 0.0
          PassLaneY = 0.0 }

    let paths =
        { InputPath = "inputs/sample-input.json"
          OutputPath = "results/sample-output.json"
          DrawingPath = "results/tubesheet-layout.dxf"
          LogPath = "logs/run.log"
          ConfigurationPath = "inputs/domain-configuration.json" }

    let configuration =
        { Defaults = input
          Options = options
          Paths = paths }
