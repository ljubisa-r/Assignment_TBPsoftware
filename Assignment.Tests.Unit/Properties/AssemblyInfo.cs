using Microsoft.VisualStudio.TestTools.UnitTesting;

// Unit testovi nemaju deljeno stanje, pa mogu paralelno.
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
