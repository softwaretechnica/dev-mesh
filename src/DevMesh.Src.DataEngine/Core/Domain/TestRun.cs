using System;

namespace DevMesh.Src.DataEngine.Core.Domain
{
    /// <summary>
    /// Represents the results of an automated test run associated with a <see cref="BuildResult"/>.
    /// </summary>
    /// <remarks>
    /// Test failures captured here can be re-injected as RAG context to feed back into
    /// the next implementation cycle.
    /// </remarks>
    public class TestRun
    {
        /// <summary>
        /// Initializes a new instance of <see cref="TestRun"/>.
        /// </summary>
        /// <param name="id">The unique identifier of this test run.</param>
        /// <param name="projectId">The identifier of the <see cref="Project"/> under test.</param>
        /// <param name="buildResultId">The identifier of the <see cref="BuildResult"/> that preceded this run.</param>
        /// <param name="totalTests">The total number of tests executed.</param>
        /// <param name="passedTests">The number of tests that passed.</param>
        /// <param name="failedTests">The number of tests that failed.</param>
        /// <param name="skippedTests">The number of tests that were skipped.</param>
        /// <param name="log">The raw test output log.</param>
        public TestRun(Guid id, Guid projectId, Guid buildResultId, int totalTests, int passedTests, int failedTests, int skippedTests, string log)
        {
            Id = id;
            ProjectId = projectId;
            BuildResultId = buildResultId;
            TotalTests = totalTests;
            PassedTests = passedTests;
            FailedTests = failedTests;
            SkippedTests = skippedTests;
            Log = log;
            ExecutedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets the unique identifier of this test run.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="Project"/> under test.
        /// </summary>
        public Guid ProjectId { get; private set; }

        /// <summary>
        /// Gets the identifier of the <see cref="BuildResult"/> that preceded this run.
        /// </summary>
        public Guid BuildResultId { get; private set; }

        /// <summary>
        /// Gets the total number of tests executed.
        /// </summary>
        public int TotalTests { get; private set; }

        /// <summary>
        /// Gets the number of tests that passed.
        /// </summary>
        public int PassedTests { get; private set; }

        /// <summary>
        /// Gets the number of tests that failed.
        /// </summary>
        public int FailedTests { get; private set; }

        /// <summary>
        /// Gets the number of tests that were skipped.
        /// </summary>
        public int SkippedTests { get; private set; }

        /// <summary>
        /// Gets the raw test output log.
        /// </summary>
        public string Log { get; private set; }

        /// <summary>
        /// Gets the UTC timestamp when the test run was executed.
        /// </summary>
        public DateTime ExecutedAt { get; private set; }

        /// <summary>
        /// Gets a value indicating whether all executed tests passed.
        /// </summary>
        public bool AllPassed => FailedTests == 0;
    }
}
