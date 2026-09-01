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
/// Represents the generated tubesheet hole pattern.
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
