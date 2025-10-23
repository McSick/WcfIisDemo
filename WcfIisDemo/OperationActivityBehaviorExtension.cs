using System;
using System.ServiceModel.Configuration;

namespace WcfIisDemo
{
    public class OperationActivityBehaviorExtension : BehaviorExtensionElement
    {
        public override Type BehaviorType => typeof(OperationActivityBehavior);
        protected override object CreateBehavior() => new OperationActivityBehavior();
    }
}
