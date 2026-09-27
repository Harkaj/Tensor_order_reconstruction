# LC_order_reconstruction
Simulation program for liquid crystal, written in C#

# Instructions for use
Program is designed to be run from the command line and currently takes no parameters
In Linux, please use form: ./LC_order_reconstruction
In Windows, please use form: LC_order_reconstruction.exe

# Input files
## Parameters
Please view the Sample_parameters.yml file for an example of a simulations parameter file
Please view the Sample_output.yml file for an example of a results visualization parameter file

### Simulation controls
Parameter file contains all relevant parameters relevant to the simulation:
- system size
- system physical size (dimensionless)
- dimensionless temperature
- anchoring strength
- elastic constants
- dielectric/diamagnetic constants

File also includes the controls:
- numerical minimization parameters
- boundary conditions
- interface conditions
- external field strength
- potential nanoparticle inclusions

## Tensor field
This file is not required, if one wants to create a tensor field as part of the simulation

Currently, the standard format for each line in the file is:   q1  q2  q3  q4  q5  q_type
with z being the fast axis, and an extra line break between each z column.
q1 - q5 are all rational numbers (variable type double) with at least 3 decimals,
q_type is the type of point calculated (e. g. liquid crystal, boundary, interface, or frozen)

