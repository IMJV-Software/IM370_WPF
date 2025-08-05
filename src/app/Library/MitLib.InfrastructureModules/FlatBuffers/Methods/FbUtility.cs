using FlatBuffers;
using System;
using System.Linq;
using System.Reflection;

namespace MitLib.InfrastructureModules.FlatBuffers.Methods
{
    public static class FbUtility
    {
        public static Ttarget Deserialize<Ttarget>(ByteBuffer loadByteBuffer)
        {
            Type typeTtarget = typeof(Ttarget);

            var methods = typeTtarget.GetMethods();
            var rootmethod = methods.FirstOrDefault(x => x.Name == "GetRootAs" + typeTtarget.Name);
            if (rootmethod != null)
            {
                var obj = rootmethod.Invoke(null, new object[] { loadByteBuffer });
                return (Ttarget)obj;
            }

            return default(Ttarget);
        }

        public static MethodInfo GetStartMethod<Tinput>(string inputString)
        {
            Type typeTinput = typeof(Tinput);

            var methods = typeTinput.GetMethods();
            return methods.FirstOrDefault(x => x.Name == "Start" + inputString);
        }

        public static MethodInfo GetStartVectorMethod<Tinput>(string inputString)
        {
            Type typeTinput = typeof(Tinput);

            var methods = typeTinput.GetMethods();
            return methods.FirstOrDefault(x => x.Name == "Start" + inputString + "Vector");
        }

        public static MethodInfo GetCreateMethod<Tinput>(string inputString)
        {
            Type typeTinput = typeof(Tinput);

            var methods = typeTinput.GetMethods();
            return methods.FirstOrDefault(x => x.Name == "Create" + inputString);
        }

        public static MethodInfo GetCreateVectorMethod<Tinput>(string inputString)
        {
            Type typeTinput = typeof(Tinput);

            var methods = typeTinput.GetMethods();
            return methods.FirstOrDefault(x => x.Name == "Create" + inputString + "Vector");
        }

        public static MethodInfo GetAddMethod<Tinput>(string inputString)
        {
            Type typeTinput = typeof(Tinput);

            var methods = typeTinput.GetMethods();
            return methods.FirstOrDefault(x => x.Name == "Add" + inputString);
        }

        public static MethodInfo GetEndMethod<Tinput>(string inputString)
        {
            Type typeTinput = typeof(Tinput);

            var methods = typeTinput.GetMethods();
            return methods.FirstOrDefault(x => x.Name == "End" + inputString);
        }
    }
}