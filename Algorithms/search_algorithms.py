from read_algo_inp import readData
from output import writeOutput
from time_taken import start_timer, time_taken

def test_readData():
    start_time = start_timer()
    data = readData()
    name = data.get("name")
    
    time = time_taken(start_time)
    output = f"Python received {name}. Algorithm completed in {time}"
    data = {"output": output}
    writeOutput(data)
    
test_readData()



'''
def a_star(start, goals, neighbors, cost, h):
...
    return {
        "explored": ["A", "C", "B", "E", "D", "F"], # red animation order
        "path": ["A", "B", "D", "F"], # green path
        "goal_reached": "F",
        "path_cost": 10,
        "expanded": 6
    }
'''