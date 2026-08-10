using System.Reflection;
using System.Runtime.CompilerServices;

namespace GIT.TransactionIdempotency.Helpers.Utils
{
    public class Utils
    {
        public static string GetMethodAndClassName(MethodBase methodbase)
        {
            MethodBase mb = GetRealMethodFromAsyncMethod(methodbase);
            var fullName = string.Format("{0}.{1}", mb.ReflectedType.FullName, mb.Name);
            //,string.Join(",", mb.getParameters().Select(s => string.Format("{0} {1}", s.ParameterType, s.Name)).ToArray()));
            return fullName;
        }

        private static MethodBase GetRealMethodFromAsyncMethod(MethodBase asyncMethod)
        {
            var generatedType = asyncMethod.DeclaringType;
            var originalType = generatedType.DeclaringType;
            var matchingMethods =
                from methodInfo in originalType.GetMethods()
                let attr = methodInfo.GetCustomAttribute<AsyncStateMachineAttribute>()
                where attr != null && attr.StateMachineType == generatedType
                select methodInfo;

            // If this throws, the async method scanning failed.
            var foundMethod = matchingMethods.Single();
            return foundMethod;
        }
    }
}
