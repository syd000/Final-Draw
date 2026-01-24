#include "accel_i2c.h"

int main(void){

    i2c accelerometer;
    accelerometer.init();

    while(1)
    {
        accelerometer.update();
    }
}