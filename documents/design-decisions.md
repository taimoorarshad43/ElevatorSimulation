# Design Decisions

## OOP Principles

The project aims to keep the codebase as object oriented as possible. This allows for good separation of concerns, easy to understand code, and easy to extend.

Classes are meant to be small and focused on a single responsibility as much as possible. This allows for easy to understand code, easy to extend, and easy to test.

## Separation of Concerns

The project aims to keep the codebase as separated as possible. This allows for easy to understand code, easy to extend, and easy to test.

For example the ElevatorController class is the orchestrator of the elevator system. It handles the scheduling of elevators and the routing of people. It also keeps track of the system state and the energy consumed.

The person class is another good example of the information expert pattern. The person class is the expert on its own state and behavior. It knows how to wait, ride, and be assigned to an elevator.

Lastly the Elevator class is another good example of the information expert pattern. The Elevator class is the expert on its own state and behavior. It knows how to move, stop, open doors, close doors, and board and unload people.

## Extensibility

The strategy pattern is used to allow for different routing strategies to be used by the elevator system. This allows for easy to extend and test the routing strategies via interfaces.

Interfaces are also used for the energy models to allow for different energy models to be used by the elevator system later if need be.

## SLA Reporting

The current build reports both global wait times and per person wait times. This is useful for the architecture team to understand the performance of the elevator system.

It also allows for 95th percentile reporting down the line if more reporting and metrics are needed. The current frontend implementations show a small part of this and can be further refined down the line.

## CLI vs Frontend

The CLI is the primary way to interact with the simulation. It is a good way to understand the simulation and the codebase. It is also a good way to test the simulation and the codebase.

Due to the modularity of the codebase and the API, we can add any sort of frontend we want to this project. In this case, the frontend was made with React and Three.js designed via Figma.

# Tradeoffs

## Step time vs Real time

We chose to use a step time implementation instead of a real time implementation. This allows for more control over the simulation and easier to understand code.

However, this can still be used to measure "time" as each step can represent any desired unit of time (seconds, milliseconds, etc). Later down the line, different speeds can be implemented by changing the step time with speed being measured in steps or units of "time".

## No Horizontal Timing

The elevator system doesn't account for horizontal movement of passengers as that would be considered a neglible amount of time.

Only vertical movement is considered for the simulation as well as the time and energy costs.

## Mechnical Engineering

We didn't consider weight, tension, or other mechanical engineering details as this would not be the consideration of the an architecture team. An architecture team is more concerned with the placement and specifications of the elevators and the building.