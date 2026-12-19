# Runs on the simulated ESP32 in Wokwi.
# Reads the slider on pin 34 and prints a number from 0 to 65535, 20 times a second.
from machine import Pin, ADC
from time import sleep

slider = ADC(Pin(34))

while True:
    value = slider.read_u16()
    print(value)
    sleep(0.05)
