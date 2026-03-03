using UnityEngine;

public interface IState
{
    void Enter();
    void Execute(); // Se ejecuta cada Update [18]
    void Exit();
}