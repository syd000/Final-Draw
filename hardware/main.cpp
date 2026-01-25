// #include "accel_i2c.h"
#include <stdio.h>
#include "pico/stdlib.h"

sleep

int main(void){

    stdio_init_all();

    sleep_ms(2000);

    for(;;){
        printf("hello over usb\n");
        sleep_ms(500);
    }
    // i2c accelerometer;
    // accelerometer.init();

    // while(1)
    // {
    //     accelerometer.update();
    // }
}