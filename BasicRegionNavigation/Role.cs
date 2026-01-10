using Core;
using MethodDecorator.Fody.Interfaces;
using System;
using System.Reflection;

namespace BasicRegionNavigation
{
    [AttributeUsage(AttributeTargets.Method)]
    public class RequireRoleAttribute : Attribute, IMethodDecorator
    {
        private Role _requiredRole;
        private MethodBase _method;

        [MethodDecorator]
        public RequireRoleAttribute(Role requiredRole)
        {
            _requiredRole = requiredRole;
        }

        public void Init(object instance, MethodBase method, object[] args)
        {
            _method = method;
        }

        public void OnEntry()
        {
            if (CurrentUserContext.role < _requiredRole)
            {
                Global.MyLogAService.Warn($"[权限不足] {CurrentUserContext.role} 无法调用 {_method.Name}，需要权限：{_requiredRole}");
                throw new UnauthorizedAccessException("权限不足");
            }
            Global.MyLogAService.Debug($"[权限通过] {CurrentUserContext.role} 执行 {_method.Name}");
        }

        public void OnExit() { }

        public void OnException(Exception exception) { }
    }
}
