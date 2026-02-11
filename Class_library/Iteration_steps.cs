using System;

namespace Class_library;

public class Minimization
{
    protected Q_tensor _Q;
    protected Parameters _P;

    public Minimization(Q_tensor Q, Parameters P)
    {
        this._Q = new Q_tensor(Q);
        this._P = new Parameters(P);
    }

}

public class Time_evolution : Minimization
{
    public Time_evolution(Q_tensor Q, Parameters P) : base(Q, P) { }
    
}
