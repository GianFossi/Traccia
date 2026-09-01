// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Domain diagnostic message codes, severities and text rendering.

namespace Tracciatura.Domain

/// <summary>
/// Severity of a domain diagnostic emitted by the ROP-style pipeline.
/// </summary>
type DomainMessageSeverity =
    | DiagnosticError
    | DiagnosticWarning

/// <summary>
/// Stable diagnostic payload for errors and warnings at the domain boundary.
/// </summary>
type DomainMessage =
    { Code: string
      Severity: DomainMessageSeverity
      Text: string }

/// <summary>
/// Centralizes domain diagnostic codes and human-readable messages.
/// </summary>
module DomainMessages =

    let private error code text =
        { Code = code
          Severity = DomainMessageSeverity.DiagnosticError
          Text = text }

    let private warning code text =
        { Code = code
          Severity = DomainMessageSeverity.DiagnosticWarning
          Text = text }

    let ofError errorValue =
        match errorValue with
        | EmptyName ->
            error "TRC-VAL-001" "Input name must contain at least one non-whitespace character."
        | NonPositiveLength(fieldName, value) ->
            error "TRC-VAL-002" $"{fieldName} must be strictly positive. Received {value:F3} mm."
        | NegativeEdgeClearance value ->
            error "TRC-VAL-003" $"Edge clearance cannot be negative. Received {value:F3} mm."
        | PitchSmallerThanHole(pitch, holeDiameter) ->
            error
                "TRC-VAL-004"
                $"Pitch must be greater than or equal to hole diameter. Received pitch {pitch:F3} mm and hole diameter {holeDiameter:F3} mm."
        | NoUsableRadius(outerDiameter, edgeClearance, holeDiameter) ->
            error
                "TRC-VAL-005"
                $"No room remains for hole centres. Received outer diameter {outerDiameter:F3} mm, edge clearance {edgeClearance:F3} mm and hole diameter {holeDiameter:F3} mm."
        | MissingDiamondDiagonal(fieldName, value) ->
            error
                "TRC-VAL-006"
                $"{fieldName} must be strictly positive for a diamond layout. Received {value:F3} mm."
        | DiamondTooSmall(majorDiagonal, minorDiagonal, holeDiameter) ->
            error
                "TRC-VAL-007"
                $"Diamond diagonals must leave room for hole centres. Received major diagonal {majorDiagonal:F3} mm, minor diagonal {minorDiagonal:F3} mm and hole diameter {holeDiameter:F3} mm."
        | NegativePassLane(fieldName, value) ->
            error "TRC-VAL-008" $"{fieldName} cannot be negative. Received {value:F3} mm."
        | NegativeLimitDiameter(fieldName, value) ->
            error "TRC-VAL-009" $"{fieldName} cannot be negative. Received {value:F3} mm."
        | NonPositiveTargetHoleCount value ->
            error "TRC-VAL-010" $"Target hole count must be strictly positive. Received {value}."
        | UnsupportedCentering value ->
            error
                "TRC-VAL-011"
                $"Centering must be TubeCenter or PatternCentroid. Received '{value}'."
        | UnsupportedLimitMode value ->
            error
                "TRC-VAL-012"
                $"Limit mode must be OuterTubeLimit, TubeCount or Both. Received '{value}'."
        | UnsupportedPattern value ->
            error
                "TRC-VAL-013"
                $"Pattern must be TEMA 30, TEMA 60, TEMA 45, TEMA 90 or Diamond. Received '{value}'."

    let ofWarning warningValue =
        match warningValue with
        | DiamondDiagonalsIgnored ->
            warning "TRC-WRN-001" "Diamond diagonals are used only by the Diamond layout pattern."

    let errorText error = (ofError error).Text

    let warningText warning = (ofWarning warning).Text
