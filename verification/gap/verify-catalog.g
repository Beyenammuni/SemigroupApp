# Independent GAP oracle for the numerical-semigroup generator catalogue.
# Input: catalog-generators.txt, one canonical comma-separated generator list per line.
# Output: gap-results.tsv, one independently computed record per input row.
LoadPackage("numericalsgps");

inputPath := "catalog-generators.txt";
outputPath := "gap-results.tsv";
input := InputTextFile(inputPath);
if input = fail then
    Error("Cannot open catalog-generators.txt");
fi;
output := OutputTextFile(outputPath, false);
if output = fail then
    CloseStream(input);
    Error("Cannot create gap-results.tsv");
fi;

WriteLine(output, "generators\tgenus\tmultiplicity\tfrobenius\tconductor\ttype\tapery\tgaps\tfundamental_gaps\tpseudo_frobenius\ttype_sequence\tsymmetric\tpseudo_symmetric\tmed\tperfect_isolated_gap_test\tarf\tsaturated\ttelescopic");

while true do
    line := ReadLine(input);
    if line = fail then
        break;
    fi;
    line := Chomp(line);
    if line = "" then
        continue;
    fi;

    # C# canonical keys contain no spaces, e.g. 5,7,9.
    generators := List(SplitString(line, ","), Int);
    S := NumericalSemigroupByGenerators(generators);
    if not IsNumericalSemigroup(S) then
        Error(Concatenation("Invalid numerical semigroup: ", line));
    fi;

    # Keep this explicit loop to avoid relying on anonymous-function parsing.
    perfectIsolatedGapTest := true;
    for gapValue in GapsOfNumericalSemigroup(S) do
        if gapValue > 0 and (gapValue - 1 in S) and (gapValue + 1 in S) then
            perfectIsolatedGapTest := false;
            break;
        fi;
    od;

    values := [
        JoinStringsWithSeparator(List(generators, String), ","),
        String(Genus(S)),
        String(Multiplicity(S)),
        String(FrobeniusNumber(S)),
        String(Conductor(S)),
        String(Type(S)),
        String(AperyList(S)),
        String(GapsOfNumericalSemigroup(S)),
        String(FundamentalGaps(S)),
        String(PseudoFrobenius(S)),
        String(TypeSequence(S)),
        String(IsSymmetric(S)),
        String(IsPseudoSymmetric(S)),
        String(IsMED(S)),
        String(perfectIsolatedGapTest),
        String(IsArf(S)),
        String(IsSaturated(S)),
        String(IsTelescopic(S))
    ];
    WriteLine(output, JoinStringsWithSeparator(values, "\t"));
od;

CloseStream(input);
CloseStream(output);
QUIT;
