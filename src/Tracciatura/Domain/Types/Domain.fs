// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Core domain input types for tubesheet geometry.

namespace Tracciatura.Domain

/// <summary>
/// Represents the raw geometry consumed by the pure layout pipeline.
/// Every length is expressed in millimetres at the domain boundary.
/// </summary>
type DomainInput =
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
