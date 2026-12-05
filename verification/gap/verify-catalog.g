# Independent oracle for exported C# numerical semigroups.
# Input: one line per semigroup; comma-separated minimal generators.
# Output: tab-separated values; list-valued fields use commas.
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

WriteLine(output, "generators\tgenus\tmultiplicity\tfrobenius\tconductor\ttype\tapery\tgaps\tpseudo_frobenius\ttype_sequence\tsymmetric\tpseudo_symmetric\tmed\tarf\tsaturated\ttelescopic");

while true do
    line := ReadLine(input);
    if line = fail then
        break;
    fi;
    line := Chomp(line);
    if line = "" then
        continue;
    fi;

    generators := List(SplitString(line, ","), x -> Int(Trim(x)));
    S := NumericalSemigroup(generators);

    if not IsNumericalSemigroup(S) then
        Error(Concatenation("Invalid numerical semigroup generators: ", line));
    fi;

    values := [
        String(generators),
        String(Genus(S)),
        String(Multiplicity(S)),
        String(FrobeniusNumber(S)),
        String(Conductor(S)),
        String(Type(S)),
        String(AperyList(S)),
        String(Gaps(S)),
        String(PseudoFrobenius(S)),
        String(TypeSequence(S)),
        String(IsSymmetric(S)),
        String(IsPseudoSymmetric(S)),
        String(IsMED(S)),
        String(IsArf(S)),
        String(IsSaturated(S)),
        String(IsTelescopic(S))
    ];
    WriteLine(output, JoinStringsWithSeparator(values, "\t"));
od;

CloseStream(input);
CloseStream(output);
QUIT;
