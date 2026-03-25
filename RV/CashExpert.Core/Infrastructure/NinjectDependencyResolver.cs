using Ninject;
using System;

namespace CashExpert.Core.Infrastructure
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 12:46:24 PM
    
    public class NinjectDependencyResolver
    {
        private IKernel kernel;
        public NinjectDependencyResolver()
        {
            kernel = new StandardKernel();
        }

        public object GetObject(Type type)
        {
            return kernel.TryGet(type);
        }

        public IKernel Kernel { get { return kernel; } }
    }
}
