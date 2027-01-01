using Rossoforge.Services.Service;
using UnityEngine;

namespace Rossogames.Inputs.Service
{
    public interface IInputsService : IService
    {
        Vector2 PointerPosition { get; }
    }
}