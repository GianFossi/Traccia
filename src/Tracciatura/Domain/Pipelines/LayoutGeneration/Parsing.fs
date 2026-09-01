// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Parsing helpers for tubesheet layout workflow options.

namespace Tracciatura.Domain

open System

module LayoutGenerationParsing =

    let private normalize (value: string) =
        value.Trim().ToLowerInvariant().Replace("°", "").Replace(" ", "")

    let tryParsePattern (value: string) : LayoutPattern option =
        if String.IsNullOrWhiteSpace value then
            Some LayoutPattern.Tema30
        else
            match normalize value with
            | "tema30"
            | "30"
            | "triangular"
            | "triangle"
            | "triangolare" -> Some LayoutPattern.Tema30
            | "tema60"
            | "60" -> Some LayoutPattern.Tema60
            | "tema45"
            | "45" -> Some LayoutPattern.Tema45
            | "tema90"
            | "90"
            | "square" -> Some LayoutPattern.Tema90
            | "diamond"
            | "diamante" -> Some LayoutPattern.Diamond
            | _ -> None

    let tryParseCentering (value: string) : CenteringMode option =
        if String.IsNullOrWhiteSpace value then
            Some CenteringMode.TubeCenter
        else
            match normalize value with
            | "tubecenter"
            | "tube"
            | "center"
            | "centro" -> Some CenteringMode.TubeCenter
            | "patterncentroid"
            | "centroid"
            | "baricentro" -> Some CenteringMode.PatternCentroid
            | _ -> None

    let tryParseLimitMode (value: string) : LimitMode option =
        if String.IsNullOrWhiteSpace value then
            Some LimitMode.OuterTubeLimit
        else
            match normalize value with
            | "outertubelimit"
            | "otl"
            | "limit" -> Some LimitMode.OuterTubeLimit
            | "tubecount"
            | "count"
            | "number" -> Some LimitMode.TubeCount
            | "outertubelimitandtubecount"
            | "both"
            | "entrambi" -> Some LimitMode.OuterTubeLimitAndTubeCount
            | _ -> None

    let isDiamond value =
        match tryParsePattern value with
        | Some LayoutPattern.Diamond -> true
        | _ -> false
