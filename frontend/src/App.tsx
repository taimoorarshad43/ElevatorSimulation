import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { SimulationScene } from "./SimulationScene";
import { simulationApi } from "./simulationApi";
import "./App.css";
import {
  ROUTING_OPTIONS,
  type RoutingStrategyType,
  type SimulationConfiguration,
  type SystemStateSnapshot,
} from "./types";

const DEFAULT_CONFIGURATION: SimulationConfiguration = {
  elevatorCount: 3,
  elevatorCapacity: 8,
  minFloor: 0,
  maxFloor: 9,
  baseMoveEnergy: 1,
  energyPerAdditionalCapacityUnit: 1.5,
  elevatorStrategies: null,
};

function toValidStrategies(
  elevatorCount: number,
  strategies: RoutingStrategyType[] | null,
): RoutingStrategyType[] {
  if (strategies && strategies.length === elevatorCount) {
    return strategies;
  }
  return Array.from({ length: elevatorCount }, () => "Look");
}

function clampFloor(value: number, minFloor: number, maxFloor: number): number {
  return Math.min(maxFloor, Math.max(minFloor, value));
}

function App() {
  const [configuration, setConfiguration] = useState<SimulationConfiguration>(DEFAULT_CONFIGURATION);
  const [systemState, setSystemState] = useState<SystemStateSnapshot | null>(null);
  const [personStartFloor, setPersonStartFloor] = useState(0);
  const [personDestinationFloor, setPersonDestinationFloor] = useState(1);
  const [stepCount, setStepCount] = useState(1);
  const [autoStepMs, setAutoStepMs] = useState(750);
  const [motionResponsiveness, setMotionResponsiveness] = useState(9);
  const [isAutoRunning, setIsAutoRunning] = useState(false);
  const [isBusy, setIsBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [isPanelCollapsed, setIsPanelCollapsed] = useState(false);
  const [isRidesPanelCollapsed, setIsRidesPanelCollapsed] = useState(false);

  const steppingInFlight = useRef(false);

  const strategyList = useMemo(
    () => toValidStrategies(configuration.elevatorCount, configuration.elevatorStrategies),
    [configuration.elevatorCount, configuration.elevatorStrategies],
  );

  const bootstrapSimulation = useCallback(async () => {
    try {
      setIsBusy(true);
      setError(null);
      const [serverConfig, state] = await Promise.all([
        simulationApi.getConfiguration(),
        simulationApi.getState(),
      ]);
      setConfiguration({
        ...serverConfig,
        elevatorStrategies: toValidStrategies(
          serverConfig.elevatorCount,
          serverConfig.elevatorStrategies,
        ),
      });
      setSystemState(state);
      setPersonStartFloor(state.minFloor);
      setPersonDestinationFloor(Math.min(state.maxFloor, state.minFloor + 1));
    } catch (caught) {
      const message = caught instanceof Error ? caught.message : "Failed to load simulation.";
      setError(message);
    } finally {
      setIsBusy(false);
    }
  }, []);

  useEffect(() => {
    void bootstrapSimulation();
  }, [bootstrapSimulation]);

  const stepSimulation = useCallback(async (count: number) => {
    if (count <= 0 || steppingInFlight.current) {
      return;
    }

    steppingInFlight.current = true;
    try {
      const state = await simulationApi.stepSimulation(count);
      setSystemState(state);
      setError(null);
    } catch (caught) {
      const message = caught instanceof Error ? caught.message : "Unable to step simulation.";
      setError(message);
      setIsAutoRunning(false);
    } finally {
      steppingInFlight.current = false;
    }
  }, []);

  useEffect(() => {
    if (!isAutoRunning) {
      return;
    }
    const timer = window.setInterval(() => {
      void stepSimulation(1);
    }, autoStepMs);
    return () => window.clearInterval(timer);
  }, [autoStepMs, isAutoRunning, stepSimulation]);

  const applyConfiguration = useCallback(async () => {
    try {
      setIsBusy(true);
      setError(null);
      const state = await simulationApi.configureSimulation({
        ...configuration,
        elevatorStrategies: strategyList,
      });
      setSystemState(state);
      setPersonStartFloor(clampFloor(personStartFloor, state.minFloor, state.maxFloor));
      setPersonDestinationFloor(clampFloor(personDestinationFloor, state.minFloor, state.maxFloor));
    } catch (caught) {
      const message = caught instanceof Error ? caught.message : "Unable to configure simulation.";
      setError(message);
      setIsAutoRunning(false);
    } finally {
      setIsBusy(false);
    }
  }, [configuration, personDestinationFloor, personStartFloor, strategyList]);

  const startSimulation = useCallback(async () => {
    await applyConfiguration();
    setIsAutoRunning(true);
  }, [applyConfiguration]);

  const resetSimulation = useCallback(async () => {
    try {
      setIsBusy(true);
      setError(null);
      const state = await simulationApi.resetSimulation();
      setSystemState(state);
      setIsAutoRunning(false);
    } catch (caught) {
      const message = caught instanceof Error ? caught.message : "Unable to reset simulation.";
      setError(message);
    } finally {
      setIsBusy(false);
    }
  }, []);

  const addPerson = useCallback(async () => {
    if (!systemState) {
      return;
    }

    try {
      setIsBusy(true);
      setError(null);
      const state = await simulationApi.addPerson(personStartFloor, personDestinationFloor);
      setSystemState(state);
    } catch (caught) {
      const message = caught instanceof Error ? caught.message : "Unable to add person.";
      setError(message);
    } finally {
      setIsBusy(false);
    }
  }, [personDestinationFloor, personStartFloor, systemState]);

  const updateElevatorCount = (nextCount: number) => {
    setConfiguration((current) => ({
      ...current,
      elevatorCount: nextCount,
      elevatorStrategies: toValidStrategies(nextCount, current.elevatorStrategies),
    }));
  };

  const updateStrategy = (elevatorId: number, strategy: RoutingStrategyType) => {
    setConfiguration((current) => {
      const nextStrategies = toValidStrategies(
        current.elevatorCount,
        current.elevatorStrategies,
      );
      nextStrategies[elevatorId] = strategy;
      return {
        ...current,
        elevatorStrategies: nextStrategies,
      };
    });
  };

  const canAddPerson = personStartFloor !== personDestinationFloor && !!systemState;
  const minFloor = systemState?.minFloor ?? configuration.minFloor;
  const maxFloor = systemState?.maxFloor ?? configuration.maxFloor;

  return (
    <div className="layout">
      <main className="visualization">
        <button
          type="button"
          className="panel-toggle"
          onClick={() => setIsPanelCollapsed((collapsed) => !collapsed)}
        >
          {isPanelCollapsed ? "Show Controls" : "Hide Controls"}
        </button>

        {systemState ? (
          <>
            <div className="stats-grid">
              <article>
                <span>Controller Steps</span>
                <strong>{systemState.controllerSteps}</strong>
              </article>
              <article>
                <span>Total Energy</span>
                <strong>{systemState.totalEnergyConsumed.toFixed(2)}</strong>
              </article>
              <article>
                <span>Wait Step Increments</span>
                <strong>{systemState.totalWaitStepIncrements}</strong>
              </article>
              <article>
                <span>Ride Step Increments</span>
                <strong>{systemState.totalRideStepIncrements}</strong>
              </article>
              <article>
                <span>Waiting / Riding / Arrived</span>
                <strong>
                  {systemState.waitingPeopleCount} / {systemState.ridingPeopleCount} /{" "}
                  {systemState.arrivedPeopleCount}
                </strong>
              </article>
            </div>

            <div className="scene-card">
              <SimulationScene
                state={systemState}
                motionResponsiveness={motionResponsiveness}
              />
            </div>

            <section className={`rides-panel ${isRidesPanelCollapsed ? "collapsed" : ""}`}>
              <button
                type="button"
                className="rides-toggle"
                onClick={() => setIsRidesPanelCollapsed((collapsed) => !collapsed)}
              >
                {isRidesPanelCollapsed ? "Show Ride Timings" : "Hide Ride Timings"}
              </button>
              {!isRidesPanelCollapsed && (
                <div className="rides-content">
                  <h2>Per Person Ride Timings</h2>
                  {systemState.people.length === 0 ? (
                    <p className="empty">No riders yet.</p>
                  ) : (
                    <div className="table-wrap">
                      <table>
                        <thead>
                          <tr>
                            <th>Person</th>
                            <th>Trip</th>
                            <th>State</th>
                            <th>Wait Steps</th>
                            <th>Ride Steps</th>
                            <th>Total Steps</th>
                          </tr>
                        </thead>
                        <tbody>
                          {systemState.people.map((person) => (
                            <tr key={person.personId}>
                              <td>P{person.personId}</td>
                              <td>
                                {person.startFloor} -&gt; {person.destinationFloor}
                              </td>
                              <td>{person.state}</td>
                              <td>{person.waitSteps}</td>
                              <td>{person.rideSteps}</td>
                              <td>{person.totalSteps}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  )}
                </div>
              )}
            </section>
          </>
        ) : (
          <div className="scene-card loading">
            <p>{isBusy ? "Loading simulation..." : "Waiting for simulation state."}</p>
          </div>
        )}
      </main>

      <aside className={`panel ${isPanelCollapsed ? "collapsed" : ""}`}>
        <h1>Elevator Simulation</h1>
        <p className="subtitle">React + Three.js frontend for your C# simulation API.</p>

        {error && <p className="error">{error}</p>}

        <section className="card">
          <h2>Simulation Setup</h2>
          <div className="grid-two">
            <label>
              Elevators
              <input
                type="number"
                min={1}
                max={50}
                value={configuration.elevatorCount}
                onChange={(event) => updateElevatorCount(Number(event.target.value))}
              />
            </label>
            <label>
              Capacity
              <input
                type="number"
                min={1}
                max={15}
                value={configuration.elevatorCapacity}
                onChange={(event) =>
                  setConfiguration((current) => ({
                    ...current,
                    elevatorCapacity: Number(event.target.value),
                  }))
                }
              />
            </label>
            <label>
              Min floor
              <input
                type="number"
                value={configuration.minFloor}
                onChange={(event) =>
                  setConfiguration((current) => ({
                    ...current,
                    minFloor: Number(event.target.value),
                  }))
                }
              />
            </label>
            <label>
              Max floor
              <input
                type="number"
                value={configuration.maxFloor}
                onChange={(event) =>
                  setConfiguration((current) => ({
                    ...current,
                    maxFloor: Number(event.target.value),
                  }))
                }
              />
            </label>
            <label>
              Base move energy
              <input
                type="number"
                step="0.1"
                min={0}
                value={configuration.baseMoveEnergy}
                onChange={(event) =>
                  setConfiguration((current) => ({
                    ...current,
                    baseMoveEnergy: Number(event.target.value),
                  }))
                }
              />
            </label>
            <label>
              Extra cap energy
              <input
                type="number"
                step="0.1"
                min={0}
                value={configuration.energyPerAdditionalCapacityUnit}
                onChange={(event) =>
                  setConfiguration((current) => ({
                    ...current,
                    energyPerAdditionalCapacityUnit: Number(event.target.value),
                  }))
                }
              />
            </label>
          </div>

          <h3>Routing Strategy Per Elevator</h3>
          <div className="strategy-list">
            {strategyList.map((strategy, elevatorId) => (
              <label key={`strategy-${elevatorId}`}>
                E{elevatorId}
                <select
                  value={strategy}
                  onChange={(event) =>
                    updateStrategy(elevatorId, event.target.value as RoutingStrategyType)
                  }
                >
                  {ROUTING_OPTIONS.map((option) => (
                    <option key={option} value={option}>
                      {option.toUpperCase()}
                    </option>
                  ))}
                </select>
              </label>
            ))}
          </div>

          <div className="actions">
            <button type="button" onClick={() => void applyConfiguration()} disabled={isBusy}>
              Apply
            </button>
            <button type="button" onClick={() => void startSimulation()} disabled={isBusy}>
              Start
            </button>
            <button type="button" onClick={() => void resetSimulation()} disabled={isBusy}>
              Reset
            </button>
          </div>
        </section>

        <section className="card">
          <h2>Runtime Controls</h2>
          <div className="grid-two">
            <label>
              Step count
              <input
                type="number"
                min={1}
                value={stepCount}
                onChange={(event) => setStepCount(Math.max(1, Number(event.target.value)))}
              />
            </label>
            <label>
              Auto step (ms)
              <input
                type="number"
                min={100}
                step={50}
                value={autoStepMs}
                onChange={(event) => setAutoStepMs(Math.max(100, Number(event.target.value)))}
              />
            </label>
          </div>

          <label>
            Animation responsiveness
            <input
              type="range"
              min={4}
              max={18}
              value={motionResponsiveness}
              onChange={(event) => setMotionResponsiveness(Number(event.target.value))}
            />
          </label>

          <div className="actions">
            <button type="button" onClick={() => void stepSimulation(stepCount)} disabled={isBusy}>
              Step x{stepCount}
            </button>
            <button
              type="button"
              onClick={() => setIsAutoRunning((running) => !running)}
              disabled={isBusy}
            >
              {isAutoRunning ? "Pause" : "Auto Run"}
            </button>
          </div>
        </section>

        <section className="card">
          <h2>Add Person</h2>
          <div className="grid-two">
            <label>
              Start floor
              <input
                type="number"
                min={minFloor}
                max={maxFloor}
                value={personStartFloor}
                onChange={(event) => setPersonStartFloor(Number(event.target.value))}
              />
            </label>
            <label>
              Destination floor
              <input
                type="number"
                min={minFloor}
                max={maxFloor}
                value={personDestinationFloor}
                onChange={(event) => setPersonDestinationFloor(Number(event.target.value))}
              />
            </label>
          </div>
          <button type="button" onClick={() => void addPerson()} disabled={!canAddPerson || isBusy}>
            Add Trip
          </button>
        </section>
      </aside>
    </div>
  );
}

export default App;
