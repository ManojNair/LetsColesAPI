def guess_shape(sides):
    if sides == 3:
        return "Triangle"
    elif sides == 4:
        return "Quadrilateral"
    elif sides == 5:
        return "Pentagon"
    elif sides == 6:
        return "Hexagon"
    else:
        return "Shape not recognized"

        