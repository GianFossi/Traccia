// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Workflow option and intermediate-step types for layout generation.

namespace Tracciatura.Domain

/// <summary>
/// The supported tubesheet hole layout families.
/// </summary>
type LayoutPattern =
    | Tema30
    | Tema60
    | Tema45
    | Tema90
    | Diamond

    member this.DisplayName =
        match this with
        | Tema30 -> "TEMA 30"
        | Tema60 -> "TEMA 60"
        | Tema45 -> "TEMA 45"
        | Tema90 -> "TEMA 90"
        | Diamond -> "Diamond"

type CenteringMode =
    | TubeCenter
    | PatternCentroid

    member this.DisplayName =
        match this with
        | TubeCenter -> "Tube center"
        | PatternCentroid -> "Pattern centroid"

type LimitMode =
    | OuterTubeLimit
    | TubeCount
    | OuterTubeLimitAndTubeCount

    member this.DisplayName =
        match this with
        | OuterTubeLimit -> "Outer tube limit"
        | TubeCount -> "Tube count"
        | OuterTubeLimitAndTubeCount -> "Outer tube limit and tube count"
