=====================
2026-11-26 21:10:04
Project: Assembly-CSharp-Editor.csproj
LimitedFunctionality
System.AggregateException: Project system data flow 'DynamicOrderPrecedenceDataSourceImporter`3: 37900191' closed because of an exception.
Collection was modified; enumeration operation may not execute.
---> (Inner Exception #0) System.InvalidOperationException: Collection was modified; enumeration operation may not execute.
   at System.ThrowHelper.ThrowInvalidOperationException(ExceptionResource resource)
   at System.Collections.Generic.List`1.Enumerator.MoveNextRare()
   at System.Linq.Enumerable.WhereSelectEnumerableIterator`2.MoveNext()
   at System.Collections.Generic.List`1.InsertRange(Int32 index, IEnumerable`1 collection)
   at SyntaxTree.VisualStudio.Unity.Debugger.DebugTargetEnumValuesGenerator.GetEnumValues()
   at SyntaxTree.VisualStudio.Unity.Debugger.DebugTargetGenerator.PostUpdates()
   at Microsoft.VisualStudio.ProjectSystem.OnceInitializedOnceDisposed.EnsureInitialized(Boolean allowInitializing)
   at SyntaxTree.VisualStudio.Unity.Debugger.DebugTargetGenerator.get_SourceBlock()
   at Microsoft.VisualStudio.ProjectSystem.DynamicOrderPrecedenceDataSourceImporter`3.<>c__DisplayClass6_0.<LinkExternalInput>b__0(IProjectVersionedValue`1 imports)
   at Microsoft.VisualStudio.ProjectSystem.TransformBlockSlim`2.TransformBlockSlimSync.ProcessInputAsync(TInput input)
   at Microsoft.VisualStudio.ProjectSystem.DataReceivingBlockSlim`1.<ProcessInputQueueAsync>d__5.MoveNext()
<--- (Inner Exception #0) 
===================
2026-11-26 21:10:04
Project: Assembly-CSharp-Editor.csproj
LimitedFunctionality
System.AggregateException: Project system data flow 'DebugTargetsSubscriptionService: 44599058' closed because of an exception.
Collection was modified; enumeration operation may not execute.
---> (Inner Exception #0) System.InvalidOperationException: Collection was modified; enumeration operation may not execute.
   at System.ThrowHelper.ThrowInvalidOperationException(ExceptionResource resource)
   at System.Collections.Generic.List`1.Enumerator.MoveNextRare()
   at System.Linq.Enumerable.WhereSelectEnumerableIterator`2.MoveNext()
   at System.Collections.Generic.List`1.InsertRange(Int32 index, IEnumerable`1 collection)
   at SyntaxTree.VisualStudio.Unity.Debugger.DebugTargetEnumValuesGenerator.GetEnumValues()
   at SyntaxTree.VisualStudio.Unity.Debugger.DebugTargetGenerator.PostUpdates()
   at Microsoft.VisualStudio.ProjectSystem.OnceInitializedOnceDisposed.EnsureInitialized(Boolean allowInitializing)
   at SyntaxTree.VisualStudio.Unity.Debugger.DebugTargetGenerator.get_SourceBlock()
   at Microsoft.VisualStudio.ProjectSystem.DynamicOrderPrecedenceDataSourceImporter`3.<>c__DisplayClass6_0.<LinkExternalInput>b__0(IProjectVersionedValue`1 imports)
   at Microsoft.VisualStudio.ProjectSystem.TransformBlockSlim`2.TransformBlockSlimSync.ProcessInputAsync(TInput input)
   at Microsoft.VisualStudio.ProjectSystem.DataReceivingBlockSlim`1.<ProcessInputQueueAsync>d__5.MoveNext()
<--- (Inner Exception #0) 
===================
