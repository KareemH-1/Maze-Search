from read_algo_inp import readData
from output import writeOutput

def test_readData():
    data = readData()
    name = data.get("name")
    
    output = f"Python received {name}"
    data = {"output": output}
    writeOutput(data)
    
test_readData()