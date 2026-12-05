using Microsoft.VisualStudio.TestTools.UnitTesting;

// UI testovi upravljaju jednim prozorom aplikacije, pa ne smeju da se izvršavaju paralelno.
[assembly: DoNotParallelize]
