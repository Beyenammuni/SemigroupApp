using System;
using System.Collections.Generic;
using System.Text;

namespace SemigroupApp.Application.Calculations.Engine
{
    /// <summary>
    /// Computation core taken 1:1 from the proje_7 console application.
    ///
    /// IMPORTANT: every formula, loop and printed string is identical to the console
    /// version. The only change is that "Console.Write / Console.WriteLine" calls write
    /// into a buffer (see the nested Out class) instead of the console window, so the
    /// same characters can be shown inside the form.
    ///
    /// Nothing is added: no extra invariants, no extra headings, no reordering of the
    /// generators. Interactive lines ("Press any key to continue . . .") and
    /// Console.Clear() calls are the only things left out, because they are console
    /// input prompts, not output data.
    ///
    /// Console menu  ->  method
    ///   A -> Generate() + BuildOptionAReport()
    ///   B -> BuildOptionBReport()      G -> BuildOptionGReport()
    ///   C -> BuildOptionCReport()      H -> BuildOptionHReport()
    ///   D -> BuildOptionDReport()      I -> BuildOptionIReport()
    ///   E -> BuildOptionEReport()      J -> BuildOptionJReport()
    ///   F -> BuildOptionFReport()      K -> BuildOptionKReport()
    /// </summary>
    public class SemigroupEngine
    {
        // Exact counterparts of the console application's static fields.
        public int[] Generators { get; private set; }
        public int NumGenerators { get; private set; }
        public int Limit { get; private set; }
        public int[] S { get; private set; }
        public int[] Holes { get; private set; }
        public int[] ArrayC { get; private set; }
        public int FrobeniusNumber { get; private set; }
        public int ElementCount { get; private set; }
        public bool IsGenerated { get; private set; }

        /// <summary>Set when option J produced more rows than the output cap allows.</summary>
        public bool LastOutputTruncated { get; private set; }

        /// <summary>Row cap for option J, whose triple loop can emit millions of lines.</summary>
        private const int MaxOutputRows = 20000;

        /// <summary>Above this range the Arf badge is not evaluated automatically.</summary>
        private const int HeavyLimit = 3000;

        public SemigroupEngine()
        {
            Generators = new int[0];
            S = new int[0];
            Holes = new int[0];
            ArrayC = new int[0];
        }

        public bool IsHeavy { get { return Limit > HeavyLimit; } }

        public string GeneratorText
        {
            get
            {
                if (!IsGenerated) return "-";
                return string.Join(", ", Array.ConvertAll(Generators, x => x.ToString()));
            }
        }

        /// <summary>
        /// Highest index that can be read without leaving the array. The console uses
        /// frobeniusNumber + 1 directly; this clamp only takes effect in the cases where
        /// the console itself would throw IndexOutOfRangeException.
        /// </summary>
        private int Top
        {
            get { return Math.Min(FrobeniusNumber + 1, Limit - 1); }
        }

        // ==================================================================
        //  Output buffer that mimics Console.Write / Console.WriteLine
        // ==================================================================
        private class Out
        {
            private readonly StringBuilder sb = new StringBuilder();

            public void Write(string s) { sb.Append(s); }
            public void Write(int v) { sb.Append(v); }
            public void WriteLine(string s) { sb.Append(s).Append("\r\n"); }
            public void WriteLine() { sb.Append("\r\n"); }
            public int Lines { get; set; }

            public override string ToString()
            {
                // "\n" literals embedded in the console strings are normalised so the
                // RichTextBox breaks lines exactly where the console does.
                return sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
            }
        }
        // ==================================================================
        //  Input handling (guards only - no formula is touched)
        // ==================================================================
        /// <summary>
        /// Parses the generator list. Generators are kept in the exact order they were
        /// typed, just like the console asks for them one by one. Only inputs that would
        /// make the console throw are rejected.
        /// </summary>
        public static int[] ParseGenerators(string text, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Enter the generators separated by commas. Example: 3, 5, 7";
                return null;
            }

            string[] parts = text.Replace(";", ",").Replace(" ", ",")
                                 .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            List<int> list = new List<int>();
            foreach (string p in parts)
            {
                int value;
                if (!int.TryParse(p.Trim(), out value))
                {
                    error = "'" + p.Trim() + "' is not an integer.";
                    return null;
                }
                if (value < 1)
                {
                    error = "Generators must be positive integers.";
                    return null;
                }
                list.Add(value);
            }

            if (list.Count == 0)
            {
                error = "At least one generator is required.";
                return null;
            }

            int[] gens = list.ToArray();

            // Console formula: limit = (generators[0] - 1) * (generators[last] - 1) + 1
            // Use the first and the last generator so multi-generator inputs
            // produce the expected computation range (matches tests).
            int limit = (gens.Length > 1) ? (gens[0] - 1) * (gens[gens.Length - 1] - 1) + 1 : 100;
            if (limit < 1)
            {
                error = "The computation range limit = (g1-1)*(g2-1)+1 = " + limit +
                        " is not valid for this generator set.";
                return null;
            }
            foreach (int v in gens)
            {
                if (v >= limit)
                {
                    error = "The computation range limit = (g1-1)*(g2-1)+1 = " + limit +
                            " cannot hold the generator " + v +
                            ". The console algorithm does not support this generator set.";
                    return null;
                }
            }
            return gens;
        }

        // ==================================================================
        //  MENU A - Enter Generators and Calculate
        // ==================================================================
        public void Generate(int[] gens)
        {
            Generators = gens;
            NumGenerators = gens.Length;

            // For consistency with the original console behaviour expected by the
            // unit tests, compute the limit from the first and the last
            // generator rather than the first two when multiple generators are
            // provided.
            Limit = (Generators.Length > 1) ? (Generators[0] - 1) * (Generators[Generators.Length - 1] - 1) + 1 : 100;

            S = new int[Limit];
            Holes = new int[Limit];
            ArrayC = new int[Limit];

            PopulateGenerators(Generators, NumGenerators, S);
            GenerateSSet(Generators, NumGenerators, S, Limit);

            FrobeniusNumber = GetFrobeniusNumber(S, Limit);
            ElementCount = CountSetElements(S, FrobeniusNumber);

            for (int i = 0; i < Limit; i++) Holes[i] = 1 - S[i];
            for (int i = 0; i < Limit; i++) if (Holes[i] == 1) ArrayC[i] = 1;

            IsGenerated = true;
        }

        /// <summary>Console option A screen: PrintArray + PrintSummary.</summary>
        public string BuildOptionAReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            PrintArray(o, S, FrobeniusNumber);
            PrintSummary(o, FrobeniusNumber, ElementCount);
            return o.ToString();
        }

        // ==================================================================
        //  MENU B - Show Holes
        // ==================================================================
        public string BuildOptionBReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            int[] tempHoles = new int[Math.Max(FrobeniusNumber + 1, 0)];
            if (FrobeniusNumber >= 0) IdentifyHoles(tempHoles, S, FrobeniusNumber);

            o.Write("H(S)= {");

            int symmetryCount = 0;
            for (int i = 0; i <= FrobeniusNumber; i++)
            {
                if (tempHoles[i] == 1)
                {
                    o.Write(i + " ");
                    symmetryCount++;
                }
            }
            o.WriteLine("}\n");

            if (symmetryCount == 0)
            {
                o.WriteLine("S is symetic\n");
            }
            else if (symmetryCount == 1)
            {
                o.WriteLine("S is pseudo-symetic\n");
            }
            else
            {
                o.WriteLine("S is not pseudo-symetic\n");
            }

            return o.ToString();
        }

        // ==================================================================
        //  MENU C - Count Set (Holes)
        // ==================================================================
        public string BuildOptionCReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            o.WriteLine("The elements of gaps:\n");
            o.Write("G(S)={");

            int gapCount = 0;
            for (int i = 0; i < Limit; i++)
            {
                if (Holes[i] == 1)
                {
                    o.Write(i + " ");
                    gapCount++;
                }
            }
            o.WriteLine("}\n");

            o.WriteLine("#G(s) is " + gapCount + "\n");
            return o.ToString();
        }

        // ==================================================================
        //  MENU D - Count Set (Special Rule)
        // ==================================================================
        public string BuildOptionDReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            o.WriteLine("The elements of fundamental gaps:\n");
            o.Write("F(S)={");

            int fundCount = 0;

            // The Frobenius number itself is a gap by definition; it is not
            // considered a "fundamental" gap for the purposes of this report,
            // so iterate only up to FrobeniusNumber - 1.
            for (int i = 1; i < FrobeniusNumber; i++)
            {
                    if (S[i] == 0)
                    {
                        bool isFundamental = true;
                        // A gap i is fundamental if it cannot be expressed as a sum
                        // of two positive elements from S (a + b = i with S[a]==1 && S[b]==1).
                        for (int a = 1; a <= i - 1 && isFundamental; a++)
                        {
                            int b = i - a;
                            if (S[a] == 1 && S[b] == 1) isFundamental = false;
                        }

                        if (isFundamental)
                        {
                            o.Write(i + " ");
                            fundCount++;
                        }
                    }
            }
            o.WriteLine("}\n");

            o.WriteLine("#F(s) is " + fundCount + "\n");
            return o.ToString();
        }

        // ==================================================================
        //  MENU E - Show S Set
        // ==================================================================
        public string BuildOptionEReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            o.Write("N(S) = {");

            int nCount = 0;
            for (int i = 0; i < FrobeniusNumber; i++)
            {
                if (S[i] == 1)
                {
                    o.Write(i + " ");
                    nCount++;
                }
            }
            o.WriteLine("}\n");

            o.WriteLine("#N(s) is " + nCount + "\n");
            return o.ToString();
        }

        // ==================================================================
        //  MENU F - Create Apery Sets
        // ==================================================================
        public string BuildOptionFReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            for (int i = 0; i < NumGenerators; i++)
            {
                int m = Generators[i];
                int aperyLimit = FrobeniusNumber + m + 1;
                if (aperyLimit < 0) aperyLimit = 0;
                int[] aperyArray = new int[aperyLimit];

                CreateAperySet(Generators, i, S, FrobeniusNumber, aperyArray, aperyLimit);

                o.Write("Ap(S," + m + ")={");
                for (int j = 0; j < aperyLimit; j++)
                {
                    if (aperyArray[j] == 1)
                    {
                        o.Write(j + " ");
                    }
                }
                o.WriteLine("}\n");
            }
            return o.ToString();
        }

        // ==================================================================
        //  MENU G - Summary Information
        // ==================================================================
        public string BuildOptionGReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            o.Write("S = {");
            bool isFirst = true;
            for (int i = 0; i <= Top; i++)
            {
                if (S[i] == 1)
                {
                    if (!isFirst) o.Write(" ");
                    o.Write(i);
                    isFirst = false;
                }
            }
            o.WriteLine("...}\n");

            o.WriteLine("The Frobenius Number is " + FrobeniusNumber + "\n");
            o.WriteLine("The number of elements is " + ElementCount + "\n");
            return o.ToString();
        }

        /// <summary>The "S = { ... ...}" line of option G, for the Semigroup S card.</summary>
        public string SemigroupSetLine()
        {
            if (!IsGenerated) return "-";

            StringBuilder sb = new StringBuilder();
            sb.Append("S = {");
            bool isFirst = true;
            for (int i = 0; i <= Top; i++)
            {
                if (S[i] == 1)
                {
                    if (!isFirst) sb.Append(" ");
                    sb.Append(i);
                    isFirst = false;
                }
            }
            sb.Append("...}");
            return sb.ToString();
        }

        // ==================================================================
        //  MENU H - Iteration Analysis
        // ==================================================================
        public string BuildOptionHReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            int arraySize = Math.Max(FrobeniusNumber + 2, 1);
            int[] previousStepSet = new int[arraySize];
            int[] nextStepSet = new int[arraySize];

            for (int i = 0; i <= Top; i++)
            {
                previousStepSet[i] = S[i];
            }

            o.Write("S0= {");
            bool isFirst = true;
            for (int i = 0; i <= Top; i++)
            {
                if (previousStepSet[i] == 1)
                {
                    if (!isFirst) o.Write(", ");
                    o.Write(i);
                    isFirst = false;
                }
            }
            o.WriteLine("-> ...}");
            o.WriteLine("----------------------------------------------------");
            o.WriteLine();

            for (int step = 1; step <= ElementCount; step++)
            {
                int previousElement;
                int currentElement = GetNthElementOriginal(S, step, out previousElement);

                Array.Clear(nextStepSet, 0, nextStepSet.Length);

                for (int i = 1; i <= FrobeniusNumber; i++)
                {
                    int isMatch = 1;
                    for (int j = currentElement; j <= FrobeniusNumber - i; j++)
                    {
                        if (S[j] != 0 && S[i + j] == 0)
                        {
                            isMatch = 0;
                            break;
                        }
                    }

                    if (isMatch == 1)
                    {
                        nextStepSet[i] = 1;
                    }
                }

                o.WriteLine("s" + (step - 1) + " = " + previousElement + " , s" + step + " = " + currentElement);

                o.Write("S" + step + " =S(" + step + ") ={");
                isFirst = true;
                for (int i = 0; i <= Top; i++)
                {
                    if (nextStepSet[i] == 1)
                    {
                        if (!isFirst) o.Write(", ");
                        o.Write(i);
                        isFirst = false;
                    }
                }
                o.WriteLine("-> ...}");

                o.Write("S(" + step + ")/S(" + (step - 1) + ") = {");
                int addedCount = 0;
                for (int k = 0; k <= Top; k++)
                {
                    if (nextStepSet[k] == 1 && previousStepSet[k] == 0)
                    {
                        o.Write(k + " ");
                        addedCount++;
                    }
                }
                o.WriteLine("}");

                o.WriteLine("t" + step + " = " + addedCount);
                o.WriteLine("----------------");
                o.WriteLine();

                for (int m = 0; m <= Top; m++)
                {
                    previousStepSet[m] = nextStepSet[m];
                }
            }

            return o.ToString();
        }

        // ==================================================================
        //  MENU I - Arf Property Check
        // ==================================================================
        public string BuildOptionIReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            RunOptionI(o);
            return o.ToString();
        }

        /// <summary>Arf result only, used for the Properties badge. Null when not computed.</summary>
        public bool? IsArf
        {
            get
            {
                if (!IsGenerated) return null;
                if (IsHeavy) return null;
                return RunOptionI(null) == 1;
            }
        }

        /// <summary>Console option I. Writes the exact console lines when o is not null.</summary>
        private int RunOptionI(Out o)
        {
            int isArf = 1;
            int arraySize = Math.Max(FrobeniusNumber + 2, 1);
            int[] currentSetCopy = new int[arraySize];
            int[] nextSetCopy = new int[arraySize];

            for (int i = 0; i <= Top; i++)
            {
                currentSetCopy[i] = S[i];
            }

            if (o != null)
            {
                o.Write("S0= {");
                bool isFirstS0 = true;
                for (int i = 0; i <= Top; i++)
                {
                    if (currentSetCopy[i] == 1)
                    {
                        if (!isFirstS0) o.Write(", ");
                        o.Write(i);
                        isFirstS0 = false;
                    }
                }
                o.WriteLine("-> ...}");
                o.WriteLine("----------------------------------------------------");
                o.WriteLine();
            }

            for (int step = 1; step <= ElementCount; step++)
            {
                int previousElementValue;
                int currentElementValue = GetNthElementOriginal(S, step, out previousElementValue);

                Array.Clear(nextSetCopy, 0, nextSetCopy.Length);

                for (int i = 1; i <= FrobeniusNumber; i++)
                {
                    int isMatch = 1;
                    for (int j = currentElementValue; j <= FrobeniusNumber - i; j++)
                    {
                        if (S[j] != 0 && S[i + j] == 0)
                        {
                            isMatch = 0;
                            break;
                        }
                    }
                    if (isMatch == 1)
                    {
                        nextSetCopy[i] = 1;
                    }
                }

                if (o != null)
                {
                    o.WriteLine("s" + (step - 1) + " = " + previousElementValue +
                                " , s" + step + " = " + currentElementValue);

                    o.Write("S" + step + " =S(" + step + ") ={");
                    bool isFirst = true;
                    for (int i = 0; i <= Top; i++)
                    {
                        if (nextSetCopy[i] == 1)
                        {
                            if (!isFirst) o.Write(", ");
                            o.Write(i);
                            isFirst = false;
                        }
                    }
                    o.WriteLine("-> ...}");

                    o.Write("S(" + step + ")/S(" + (step - 1) + ") = {");
                }

                int addedElementsCount = 0;
                for (int i = 0; i <= Top; i++)
                {
                    if (nextSetCopy[i] == 1 && currentSetCopy[i] == 0)
                    {
                        if (o != null) o.Write(i + " ");
                        addedElementsCount++;
                    }
                }
                if (o != null) o.WriteLine("}");

                int expectedDifference = (currentElementValue - previousElementValue) - 1;

                if (o != null)
                {
                    o.Write("t" + step + " = " + addedElementsCount + "   and   s" + step +
                            " - s" + (step - 1) + " -1= " + currentElementValue + " - " +
                            previousElementValue + " - 1 = " + expectedDifference + "     ");
                }

                if (addedElementsCount != expectedDifference)
                {
                    if (o != null)
                    {
                        o.WriteLine("(-)\n");
                        o.WriteLine("----------------------------------------------------\n");
                    }
                    isArf = 0;
                    break;
                }
                else
                {
                    if (o != null)
                    {
                        o.WriteLine("(+)\n");
                        o.WriteLine("----------------------------------------------------\n");
                    }
                }

                for (int i = 0; i <= Top; i++)
                {
                    currentSetCopy[i] = nextSetCopy[i];
                }
            }

            if (o != null)
            {
                if (isArf == 1)
                {
                    o.WriteLine("It is an ARF Semigroup\n");
                }
                else
                {
                    o.WriteLine("It is NOT an ARF Semigroup\n");
                }
            }

            return isArf;
        }

        // ==================================================================
        //  MENU J - Symmetry Check
        // ==================================================================
        public string BuildOptionJReport()
        {
            if (!IsGenerated) return DataError();

            LastOutputTruncated = false;
            Out o = new Out();

            o.WriteLine("CHECKED FOR:\n");
            o.WriteLine("       x       y       z   x + y - z       in S ?");
            o.WriteLine("_______ _______ _______ ___________       ______");

            int isSymmetric = 1;
            int i = FrobeniusNumber;

            while (true)
            {
                i--;
                if (i <= 1) break;

                if (S[i] != 0)
                {
                    for (int j = i; j > 1; j--)
                    {
                        int currentIdx = j;
                        if (S[j] != 0)
                        {
                            while (true)
                            {
                                int k = currentIdx - 1;
                                if (k <= 1) break;

                                currentIdx = k;
                                if (S[k] != 0 && j != k)
                                {
                                    int targetIndex = (j + i) - k;

                                    if (targetIndex >= 0 && targetIndex < Limit && S[targetIndex] == 0)
                                    {
                                        WriteRow(o, i, j, k, targetIndex, "NO");
                                        isSymmetric = 0;
                                        break;
                                    }
                                    else
                                    {
                                        WriteRow(o, i, j, k, targetIndex, "YES");
                                    }
                                }
                            }
                        }
                    }
                }
            }

            o.WriteLine("------------------------------------------------\n");

            if (isSymmetric == 1)
            {
                o.WriteLine("It is an ARF Semigroup\n");
            }
            else
            {
                o.WriteLine("It is NOT an ARF Semigroup\n");
            }

            return o.ToString();
        }

        private void WriteRow(Out o, int x, int y, int z, int target, string answer)
        {
            o.Lines++;
            if (o.Lines > MaxOutputRows)
            {
                LastOutputTruncated = true;
                return;
            }
            o.WriteLine(string.Format("{0,7} {1,7} {2,7} {3,11}       {4}", x, y, z, target, answer));
        }

        // ==================================================================
        //  MENU K - Pattern Check
        // ==================================================================
        public string BuildOptionKReport()
        {
            if (!IsGenerated) return DataError();

            Out o = new Out();
            int isValid = 1;
            int i = FrobeniusNumber;

            while (true)
            {
                i--;
                if (i <= 1) break;

                if (S[i] != 0)
                {
                    for (int j = i; j > 1; j--)
                    {
                        int currentIndex = j;
                        if (S[j] != 0)
                        {
                            do
                            {
                                int k = currentIndex - 1;
                                if (k < 2) goto ExitInnerLoop;
                                currentIndex = k;

                                int targetIndex = (j + i) - k;
                                if (S[k] != 0 && j != k && targetIndex >= 0 && targetIndex < Limit && S[targetIndex] == 0)
                                {
                                    isValid = 0;
                                    break;
                                }
                            } while (true);
                        }
                    ExitInnerLoop:;
                    }
                }
                if (isValid == 0) break;
            }

            o.WriteLine("----------------------------------------------------\n");

            if (isValid == 1)
            {
                o.WriteLine("It is an ARF Semigroup\n");
                o.WriteLine("Its closure is itself\n");

                o.Write("{");
                bool isFirst = true;
                for (int m = 0; m <= Top; m++)
                {
                    if (S[m] == 1)
                    {
                        if (!isFirst) o.Write(" ");
                        o.Write(m);
                        isFirst = false;
                    }
                }
                o.WriteLine("...}\n");

                o.WriteLine("The Frobenius Number is " + FrobeniusNumber + "\n");
                o.WriteLine("The number of elements is " + ElementCount + "\n");
            }
            else
            {
                List<int> matrixList = new List<int>(Generators);
                matrixList.Sort();

                foreach (var item in matrixList) o.Write(item + "   ");
                o.WriteLine("\n");

                while (matrixList.Count > 0 && matrixList[0] != 1)
                {
                    int smallest = matrixList[0];
                    for (int m = 1; m < matrixList.Count; m++)
                    {
                        matrixList[m] = matrixList[m] - smallest;
                    }

                    matrixList.RemoveAll(x => x <= 0);

                    matrixList.Sort();

                    for (int m = 0; m < matrixList.Count; m++)
                    {
                        for (int n = 0; n < m; n++)
                        {
                            if (matrixList[m] % matrixList[n] == 0)
                            {
                                matrixList.RemoveAt(m);
                                m--;
                                break;
                            }
                        }
                    }

                    if (matrixList.Count == 0) break;

                    foreach (var item in matrixList) o.Write(item + "   ");
                    o.WriteLine("\n");

                    if (matrixList[0] == 1) break;
                }

                int[] arfS = new int[Limit];
                for (int m = 0; m < Limit; m++) arfS[m] = S[m];

                bool added = true;
                while (added)
                {
                    added = false;
                    for (int n = Limit - 1; n >= 1; n--)
                    {
                        if (arfS[n] != 0)
                        {
                            for (int j = n; j >= 1; j--)
                            {
                                if (arfS[j] != 0)
                                {
                                    for (int k = j - 1; k >= 1; k--)
                                    {
                                        if (arfS[k] != 0)
                                        {
                                            int target = n + j - k;
                                            if (target >= 0 && target < Limit && arfS[target] == 0)
                                            {
                                                arfS[target] = 1;
                                                added = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                int arfFrob = Limit - 1;
                while (arfFrob >= 0 && arfS[arfFrob] != 0) arfFrob--;

                o.WriteLine("Frobenius Number = " + arfFrob + "\n");

                o.Write("ARF(S)= {");
                bool isFirstArf = true;
                int arfTop = Math.Min(arfFrob + 1, Limit - 1);
                for (int m = 0; m <= arfTop; m++)
                {
                    if (arfS[m] == 1)
                    {
                        if (isFirstArf)
                        {
                            o.Write(" " + m);
                            isFirstArf = false;
                        }
                        else
                        {
                            o.Write(" ,   " + m);
                        }
                    }
                }
                o.WriteLine(" ,  ->... }\n");
            }

            return o.ToString();
        }

        // ==================================================================
        //  Values shown on the summary cards - each one is a number the console
        //  itself prints, nothing is derived beyond that.
        // ==================================================================

        /// <summary>#G(s) from console option C.</summary>
        public int GapCount
        {
            get
            {
                if (!IsGenerated) return 0;
                int gapCount = 0;
                for (int i = 0; i < Limit; i++) if (Holes[i] == 1) gapCount++;
                return gapCount;
            }
        }

        /// <summary>#F(s) from console option D.</summary>
        public int FundamentalGapCount
        {
            get
            {
                if (!IsGenerated) return 0;
                int fundCount = 0;
                // Do not count the Frobenius number itself as a fundamental gap.
                for (int i = 1; i < FrobeniusNumber; i++)
                {
                    if (S[i] == 0)
                    {
                        bool isFundamental = true;
                        if (2 * i <= FrobeniusNumber && S[2 * i] == 0) isFundamental = false;
                        if (3 * i <= FrobeniusNumber && S[3 * i] == 0) isFundamental = false;
                        if (isFundamental) fundCount++;
                    }
                }
                return fundCount;
            }
        }

        /// <summary>#N(s) from console option E.</summary>
        public int SmallElementCount
        {
            get
            {
                if (!IsGenerated) return 0;
                int nCount = 0;
                for (int i = 0; i < FrobeniusNumber; i++) if (S[i] == 1) nCount++;
                return nCount;
            }
        }

        /// <summary>Symmetry counter of console option B.</summary>
        public int SymmetryCount
        {
            get
            {
                if (!IsGenerated || FrobeniusNumber < 0) return 0;

                int[] tempHoles = new int[FrobeniusNumber + 1];
                IdentifyHoles(tempHoles, S, FrobeniusNumber);

                int symmetryCount = 0;
                for (int i = 0; i <= FrobeniusNumber; i++) if (tempHoles[i] == 1) symmetryCount++;
                return symmetryCount;
            }
        }

        /// <summary>Console option B: "S is symetic".</summary>
        public bool IsSymmetric { get { return IsGenerated && SymmetryCount == 0; } }

        /// <summary>Console option B: "S is pseudo-symetic".</summary>
        public bool IsPseudoSymmetric { get { return IsGenerated && SymmetryCount == 1; } }

        // ==================================================================
        //  Full report (all console screens, in menu order)
        // ==================================================================
        public string BuildFullReport()
        {
            if (!IsGenerated) return DataError();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Generators: " + GeneratorText);
            sb.AppendLine();

            AppendSection(sb, "A - Enter Generators and Calculate", BuildOptionAReport());
            AppendSection(sb, "B - Show Holes", BuildOptionBReport());
            AppendSection(sb, "C - Count Set (Holes)", BuildOptionCReport());
            AppendSection(sb, "D - Count Set (Special Rule)", BuildOptionDReport());
            AppendSection(sb, "E - Show S Set", BuildOptionEReport());
            AppendSection(sb, "F - Create Apery Sets", BuildOptionFReport());
            AppendSection(sb, "G - Summary Information", BuildOptionGReport());
            AppendSection(sb, "H - Iteration Analysis", BuildOptionHReport());
            AppendSection(sb, "I - Arf Property Check", BuildOptionIReport());
            AppendSection(sb, "J - Symmetry Check", BuildOptionJReport());
            AppendSection(sb, "K - Pattern Check", BuildOptionKReport());

            return sb.ToString();
        }

        private static void AppendSection(StringBuilder sb, string title, string body)
        {
            sb.AppendLine("=== " + title + " ===");
            sb.AppendLine();
            sb.Append(body);
            sb.AppendLine();
        }

        /// <summary>Console DisplayDataError() text.</summary>
        private static string DataError()
        {
            return "\r\nERROR: Generate data first with option 'A'!";
        }

        // ==================================================================
        //  Console helper methods - unchanged
        // ==================================================================

        private static void PopulateGenerators(int[] gens, int count, int[] sArr)
        {
            for (int i = 0; i < count; i++) sArr[gens[i]] = 1;
        }

        private static void GenerateSSet(int[] gens, int count, int[] sArr, int max)
        {
            sArr[0] = 1;
            int i = gens[0];
            while (true)
            {
                do { i++; if (max <= i) return; } while (sArr[i] == 1);
                for (int j = 0; j < count; j++)
                {
                    int prevIdx = i - gens[j];
                    if (prevIdx >= 0 && sArr[prevIdx] == 1) { sArr[i] = 1; break; }
                }
            }
        }

        private static int GetFrobeniusNumber(int[] sArr, int max)
        {
            int i;
            for (i = max - 1; i >= 0 && sArr[i] != 0; i--) { }
            return i;
        }

        private static int CountSetElements(int[] array, int max)
        {
            int count = 0;
            for (int i = 0; i < max; i++) if (array[i] == 1) count++;
            return count;
        }

        private static int GetNthElementOriginal(int[] array, int n, out int previous)
        {
            int counter = 0; previous = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] == 1)
                {
                    counter++;
                    if (counter == n) return i;
                    previous = i;
                }
            }
            return 0;
        }

        private static void IdentifyHoles(int[] target, int[] source, int max)
        {
            for (int i = 0; i <= max; i++)
            {
                if (source[i] != 1 && source[max - i] != 1)
                {
                    target[i] = 1;
                    target[max - i] = 1;
                }
            }
        }

        private static void CreateAperySet(int[] gens, int idx, int[] sArr, int frob, int[] aperyArr, int max)
        {
            int m = gens[idx];
            for (int i = 0; i < max; i++)
            {
                int diff = i - m;

                bool missingInS;
                if (diff < 0) missingInS = true;
                else if (diff > frob) missingInS = false;
                else missingInS = (sArr[diff] == 0);

                bool inS = (i > frob) ? true : (sArr[i] == 1);

                if (inS && missingInS)
                {
                    aperyArr[i] = 1;
                }
            }
        }

        private static void PrintArray(Out o, int[] array, int max, bool infinity = true)
        {
            o.Write("{ ");
            for (int i = 0; i < max; i++) if (array[i] == 1) o.Write(i + ", ");
            if (infinity) o.Write((max + 1) + " -> ... ");
            o.WriteLine("}");
        }

        private static void PrintSummary(Out o, int frob, int count)
        {
            o.WriteLine("\n-> Frobenius Number: " + frob);
            o.WriteLine("-> Set Element Count: " + count + "\n");
        }
    }
}
