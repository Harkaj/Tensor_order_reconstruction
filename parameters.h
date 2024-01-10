#ifndef PARAMETERS_H
#define PARAMETERS_H

extern int Nx, Ny, Nz, Npoints;
extern int it_max, it_mid;
extern float *Q1, *Q2, *Q3, *Q4, *Q5;
extern int *Q_type;

//Bitmask for conditions in each point
#define LC 1                //Liquid crystal
#define FROZEN 2            //Frozen (inside of particle, frozen boundary): skip this point
#define I_PLANAR 4          //Interface with planar boundary conditions
#define I_DEGENERATE 8      //Interface with planar degenerate boundary conditions
#define I_HOMEOTROPIC 16    //Interface with homeotropic boundary conditions
#define B_FREE 32           //Boundary of simulated cell: copy the values from point one step away from the boundary
#define B_PERIODIC 64       //Boundary of simulated cell: wrap around to the boundary on the other side

//Dimensionless physical parameters
#define H_ksi 100.0     //Size of system (as a multiple of ksi_b)
#define Tau -8.0        //System temperature
#define W 1000          //Anchoring strength

//In the case of different elastic constants (need to verify values and equations)
//#define K2_K1 0.5
//#define K3_K1 1.0

//#define L1 1.0
//#define L2 4.0 * (1.0 - K2_K1) / (K3_K1 + 2.0 * K2_K1 - 1.0)
//#define L3 2.0 * (K3_K1 - 1.0) / ((K3_K1 + 2.0 * K2_K1 - 1.0) * H_ksi)

//Chirality
//#define L_chiral 0.0

//Electric field strength
//#define E 0.02
#ifdef E
#define E_theta 0.0
#define E_phi 0.0

#ifdef E_varied
extern float *E_f;
#endif

#endif

//#define B 0.0           //Magnetic field strength
#ifdef B
#define B_theta 0.0
#define B_phi 0.0

#ifdef B_varied
extern float *B_f;
#endif

#endif

#define Rmin 0.0        //Numerical minimal location value
#define Rmax 1.0        //Numerical maximal location value
#define Eps (1e-5)      //Convergence parameter
#define Kor 1.0         //Overrelaxation parameter

//#define Time_dependent


#endif
