namespace MonoGameLibrary.Core.Hosting {
    /// <summary>
    /// Selects what a failed composition or initialization does with the resources it accepted.
    /// The policy is required and has no implicit default.
    /// </summary>
    public enum FailurePolicy {
        /// <summary>
        /// No policy has been selected; <see cref="GameBuilder.Build()"/> rejects this state.
        /// </summary>
        Unspecified = 0,
        
        /// <summary>
        /// The failing component releases every resource it accepted before rethrowing.
        /// </summary>
        Release = 1,
        
        /// <summary>
        /// Inspect <see cref="LifecycleFailure.RetainedObjects"/> after failure.
        /// After a failed GameHost.Initialize, call GameHost.Dispose to release the retained
        /// resources. Do not dispose those objects separately. A failed GameBuilder.Build
        /// or failed late module load transfers the listed objects to the caller for cleanup.
        /// </summary>
        Retain = 2
    }
}
