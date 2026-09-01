// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Result storage types for generated layout coordinates, row counts and final output.

namespace Tracciatura.Domain

/// <summary>
/// Represents one generated hole centre in the tubesheet coordinate system.
/// </summary>
type HolePosition =
    { Index: int
      Row: int
      Column: int
      X: float
      Y: float }

type RowCount = { Row: int; Y: float; Count: int }

/// <summary>
/// Represents validated geometry after unitless boundary values are normalized.
/// </summary>
type StepAResult =
    { NormalizedName: string
      OuterRadius: float
      UsableRadius: float
      HoleRadius: float
      Pitch: float
      MajorDiagonal: float
      MinorDiagonal: float
      Pattern: LayoutPattern
      Centering: CenteringMode
      LimitMode: LimitMode
      OuterTubeLimit: float option
      InnerTubeLimit: float
      TargetHoleCount: int option
      PassLaneX: float
      PassLaneY: float
      GridStepX: float
      GridStepY: float
      GenerationRadius: float }

/// <summary>
/// Represents the generated tubesheet hole pattern before final reporting.
/// </summary>
type StepBResult =
    { NormalizedName: string
      OuterRadius: float
      UsableRadius: float
      HoleRadius: float
      Pitch: float
      MajorDiagonal: float
      MinorDiagonal: float
      Pattern: LayoutPattern
      Centering: CenteringMode
      LimitMode: LimitMode
      OuterTubeLimit: float option
      InnerTubeLimit: float
      TargetHoleCount: int option
      PassLaneX: float
      PassLaneY: float
      RowCounts: RowCount list
      Holes: HolePosition list }

/// <summary>
/// Represents the final output of the pure domain pipeline.
/// </summary>
type DomainResult =
    { Summary: string
      OuterRadius: float
      UsableRadius: float
      HoleRadius: float
      Pitch: float
      MajorDiagonal: float
      MinorDiagonal: float
      Pattern: LayoutPattern
      Centering: CenteringMode
      LimitMode: LimitMode
      OuterTubeLimit: float
      InnerTubeLimit: float
      TargetHoleCount: int option
      PassLaneX: float
      PassLaneY: float
      RowCounts: RowCount list
      Holes: HolePosition list }
