// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Domain diagnostic types for validation errors and warnings.

namespace Tracciatura.Domain

/// <summary>
/// Represents a validation error produced before the layout is generated.
/// </summary>
type DomainError =
    | EmptyName
    | NonPositiveLength of fieldName: string * value: float
    | NegativeEdgeClearance of float
    | PitchSmallerThanHole of pitch: float * holeDiameter: float
    | NoUsableRadius of outerDiameter: float * edgeClearance: float * holeDiameter: float
    | MissingDiamondDiagonal of fieldName: string * value: float
    | DiamondTooSmall of majorDiagonal: float * minorDiagonal: float * holeDiameter: float
    | NegativePassLane of fieldName: string * value: float
    | NegativeLimitDiameter of fieldName: string * value: float
    | NonPositiveTargetHoleCount of int
    | UnsupportedCentering of string
    | UnsupportedLimitMode of string
    | UnsupportedPattern of string

type DomainWarning = | DiamondDiagonalsIgnored
