// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Unit tests for the tubesheet layout workflow and configuration persistence.

namespace Tracciatura.Tests

open System.IO
open Tracciatura.Domain
open Tracciatura.Infrastructure
open Xunit

/// <summary>
/// Covers the pure tubesheet layout pipeline.
/// Tests stay focused on deterministic domain behavior only.
/// </summary>
module PipelineTests =

    [<Fact>]
    let ``run generates square tubesheet holes inside the usable radius`` () =
        let input: DomainInput =
            { Name = "SampleCase"
              OuterDiameter = 100.0
              EdgeClearance = 10.0
              HoleDiameter = 10.0
              Pitch = 20.0
              MajorDiagonal = 0.0
              MinorDiagonal = 0.0
              Pattern = "TEMA 90"
              Centering = "TubeCenter"
              LimitMode = "OuterTubeLimit"
              OuterTubeLimit = 0.0
              InnerTubeLimit = 0.0
              TargetHoleCount = 0
              PassLaneX = 0.0
              PassLaneY = 0.0 }

        let result = Pipeline.run input

        match result with
        | Ok value ->
            Assert.Equal(
                "Tubesheet 'SampleCase': 9 tema 90 holes, pitch 20.000 mm, usable radius 35.000 mm.",
                value.Summary
            )

            Assert.Equal(9, value.Holes.Length)
            Assert.Contains(value.Holes, fun hole -> hole.X = 0.0 && hole.Y = 0.0)

            Assert.All(
                value.Holes,
                fun hole -> Assert.True(hole.X * hole.X + hole.Y * hole.Y <= 35.0 * 35.0 + 1e-9)
            )
        | Error errors -> failwithf "Expected success, but received errors: %A" errors

    [<Fact>]
    let ``run rejects a pitch smaller than the hole diameter`` () =
        let input: DomainInput =
            { DomainDefaults.input with
                Name = "InvalidCase"
                HoleDiameter = 25.0
                Pitch = 20.0 }

        match Pipeline.run input with
        | Ok _ -> failwith "Expected validation failure, but the run succeeded."
        | Error errors ->
            Assert.Contains(
                errors,
                fun error ->
                    match error with
                    | PitchSmallerThanHole _ -> true
                    | _ -> false
            )

    [<Fact>]
    let ``run trims radially to the requested tube count`` () =
        let input: DomainInput =
            { DomainDefaults.input with
                Name = "CountCase"
                LimitMode = "TubeCount"
                TargetHoleCount = 7 }

        match Pipeline.run input with
        | Ok value ->
            Assert.Equal(7, value.Holes.Length)
            Assert.Equal(Some 7, value.TargetHoleCount)
            Assert.True(value.OuterTubeLimit > 0.0)
        | Error errors -> failwithf "Expected success, but received errors: %A" errors

    [<Fact>]
    let ``run leaves pass lanes around the axes`` () =
        let input: DomainInput =
            { DomainDefaults.input with
                Name = "PassLaneCase"
                LimitMode = "OuterTubeLimit"
                OuterTubeLimit = 180.0
                PassLaneX = 40.0
                PassLaneY = 30.0 }

        match Pipeline.run input with
        | Ok value ->
            Assert.NotEmpty value.Holes

            Assert.All(
                value.Holes,
                fun hole ->
                    Assert.True(abs hole.Y >= 20.0 - 1e-9)
                    Assert.True(abs hole.X >= 15.0 - 1e-9)
            )
        | Error errors -> failwithf "Expected success, but received errors: %A" errors

    [<Fact>]
    let ``configuration store writes and reads defaults options and paths`` () =
        let filePath =
            Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "domain-configuration.json")

        let configuration = DomainDefaults.configuration

        ConfigurationStore.write filePath configuration
        let restored = ConfigurationStore.read filePath

        Assert.Equal(configuration.Defaults.Name, restored.Defaults.Name)
        Assert.Equal(configuration.Defaults.OuterDiameter, restored.Defaults.OuterDiameter)
        Assert.Equal(configuration.Options.Pattern, restored.Options.Pattern)
        Assert.Equal(configuration.Paths.DrawingPath, restored.Paths.DrawingPath)
