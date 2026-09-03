using SemigroupApp.Application.Calculations.Engine;
using System;
using System.Collections.Generic;
using System.Text;

namespace SemigroupApp.UnitTests.Calculation.Engine
{
    public class SemigroupEngineReportTests
    {
        [Fact]
        public void BuildOptionDReport_With_3_5_Should_Return_Fundamental_Gap_Count()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionDReport();

            // Assert
            Assert.Contains("The elements of fundamental gaps:", report);
            Assert.Contains("#F(s) is", report);

            Assert.Equal(1, engine.FundamentalGapCount);
        }
        [Fact]
        public void BuildOptionEReport_With_3_5_7_Should_Return_Correct_Small_Element_Count()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionEReport();

            // Assert
            Assert.Contains("N(S)", report);
            Assert.Contains("#N(s) is 2", report);

            Assert.Equal(2, engine.SmallElementCount);
        }
        [Fact]
        public void BuildOptionEReport_With_3_5_Should_Return_Correct_Small_Element_Count()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionEReport();

            // Assert
            Assert.Contains("N(S)", report);
            Assert.Contains("#N(s) is 4", report);

            Assert.Equal(4, engine.SmallElementCount);
        }
        [Fact]
        public void BuildOptionDReport_With_3_5_7_Should_Return_Fundamental_Gap_Count()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionDReport();

            // Assert
            Assert.Contains("The elements of fundamental gaps:", report);
            Assert.Contains("#F(s) is", report);

            Assert.Equal(0, engine.FundamentalGapCount);
        }
        [Fact]
        public void BuildOptionFReport_With_3_5_Should_Create_Apery_Sets_For_All_Generators()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionFReport();

            // Assert
            Assert.Contains("Ap(S,3)", report);
            Assert.Contains("Ap(S,5)", report);
        }
        [Fact]
        public void BuildOptionFReport_With_3_5_7_Should_Create_Apery_Sets_For_All_Generators()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionFReport();

            // Assert
            Assert.Contains("Ap(S,3)", report);
            Assert.Contains("Ap(S,5)", report);
            Assert.Contains("Ap(S,7)", report);
        }
        [Fact]
        public void BuildOptionGReport_With_3_5_Should_Return_Correct_Summary()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionGReport();

            // Assert
            Assert.Contains("The Frobenius Number is 7", report);
            Assert.Contains(
                $"The number of elements is {engine.ElementCount}",
                report);
        }
        [Fact]
        public void BuildOptionGReport_With_3_5_7_Should_Return_Correct_Summary()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionGReport();

            // Assert
            Assert.Contains("The Frobenius Number is 4", report);
            Assert.Contains(
                $"The number of elements is {engine.ElementCount}",
                report);
        }
        [Fact]
        public void BuildOptionHReport_With_3_5_Should_Return_Iteration_Analysis()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionHReport();

            // Assert
            Assert.NotNull(report);
            Assert.NotEmpty(report);

            Assert.Contains("S0=", report);
            Assert.Contains("s0 =", report);
            Assert.Contains("S1 =", report);
        }
        [Fact]
        public void BuildOptionHReport_With_3_5_7_Should_Return_Iteration_Analysis()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionHReport();

            // Assert
            Assert.NotNull(report);
            Assert.NotEmpty(report);

            Assert.Contains("S0=", report);
            Assert.Contains("s0 =", report);
            Assert.Contains("S1 =", report);
        }
        [Fact]
        public void IsArf_With_3_5_Should_Return_A_Result()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var result = engine.IsArf;

            // Assert
            Assert.True(result.HasValue);
        }
        [Fact]
        public void IsArf_With_3_5_7_Should_Return_A_Result()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var result = engine.IsArf;

            // Assert
            Assert.True(result.HasValue);
        }
        [Fact]
        public void BuildOptionIReport_With_3_5_Should_Return_Arf_Report()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionIReport();

            // Assert
            Assert.NotNull(report);
            Assert.NotEmpty(report);

            Assert.Contains("S0=", report);
            Assert.Contains("It is", report);
            Assert.Contains("ARF Semigroup", report);
        }
        [Fact]
        public void BuildOptionIReport_With_3_5_7_Should_Return_Arf_Report()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionIReport();

            // Assert
            Assert.NotNull(report);
            Assert.NotEmpty(report);

            Assert.Contains("S0=", report);
            Assert.Contains("It is", report);
            Assert.Contains("ARF Semigroup", report);
        }
        [Fact]
        public void BuildOptionJReport_With_3_5_7_Should_Return_Symmetry_Report()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5, 7]);

            // Act
            var report = engine.BuildOptionJReport();

            // Assert
            Assert.NotNull(report);
            Assert.NotEmpty(report);

            Assert.Contains("CHECKED FOR:", report);
        }
        [Fact]
        public void BuildOptionKReport_With_3_5_Should_Return_Pattern_Result()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildOptionKReport();

            // Assert
            Assert.NotNull(report);
            Assert.NotEmpty(report);

            Assert.Contains("Frobenius Number", report);
        }
        [Fact]
        public void BuildFullReport_With_3_5_Should_Contain_All_Options()
        {
            // Arrange
            var engine = new SemigroupEngine();
            engine.Generate([3, 5]);

            // Act
            var report = engine.BuildFullReport();

            // Assert
            Assert.NotNull(report);

            Assert.Contains("A - Enter Generators and Calculate", report);
            Assert.Contains("B - Show Holes", report);
            Assert.Contains("C - Count Set (Holes)", report);
            Assert.Contains("D - Count Set (Special Rule)", report);
            Assert.Contains("E - Show S Set", report);
            Assert.Contains("F - Create Apery Sets", report);
            Assert.Contains("G - Summary Information", report);
            Assert.Contains("H - Iteration Analysis", report);
            Assert.Contains("I - Arf Property Check", report);
            Assert.Contains("J - Symmetry Check", report);
            Assert.Contains("K - Pattern Check", report);
        }
    }
}
