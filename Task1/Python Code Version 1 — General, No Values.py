
# 1) Define Points and Persons

class Point:
    def __init__(self, name):
        self.name = name  # Name of the point 

class Person:
    def __init__(self, name, home):
        self.name = name
        self.home = home  # Reference to a Point



# 2) The getDistance function 

def getDistance(a, b):
    # In the real system this function calculates distance between two points
    # Here I don't know coordinates so I leave it as a placeholder
    pass



# 3) Select driver for one sick person

def select_driver_for_one(sick, people, club):
    best_driver = None
    best_cost = float('inf')

    for driver in people:
        if driver == sick:
            continue

        # Compute total distance if this driver drives the sick person
        cost = getDistance(club, sick.home) + getDistance(sick.home, driver.home)

        if cost < best_cost:
            best_cost = cost
            best_driver = driver

    return best_driver



# 4) Select drivers for two sick persons

def select_driver_for_two(A, B, people, club):
    drivers = [p for p in people if p != A and p != B]

    # Option 1: single driver
    best_single = None
    best_single_cost = float('inf')

    for d in drivers:
        costAB = getDistance(club, A.home) + getDistance(A.home, B.home) + getDistance(B.home, d.home)
        costBA = getDistance(club, B.home) + getDistance(B.home, A.home) + getDistance(A.home, d.home)
        total = min(costAB, costBA)
        if total < best_single_cost:
            best_single_cost = total
            best_single = d

    # Option 2: two drivers
    best_pair = None
    best_pair_cost = float('inf')

    for d1 in drivers:
        for d2 in drivers:
            if d1 == d2:
                continue
            total = getDistance(club, A.home) + getDistance(A.home, d1.home) + \
                    getDistance(club, B.home) + getDistance(B.home, d2.home)
            if total < best_pair_cost:
                best_pair_cost = total
                best_pair = (d1, d2)

    # Compare and return the best option
    if best_single_cost <= best_pair_cost:
        return ("single_driver", best_single)
    else:
        return ("two_drivers", best_pair)
