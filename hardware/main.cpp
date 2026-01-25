
#include <stdio.h>
#include <stdint.h>
#include <cstdlib>
#include "pico/stdlib.h"
#include "accel_i2c.h"


int main(void){

    stdio_init_all();

    sleep_ms(2000);

    // for(;;){
    //     printf("hello over usb\n");
    //     sleep_ms(500);
    // }
    accel_i2c accelerometer;
    accelerometer.init();

    for(;;)
    {
        accelerometer.update();
        // get the x and z data
        int accel_x_data = (int)accelerometer.x;

        int accel_z_data = (int)accelerometer.z;
        
        if(abs(accel_x_data) >= 40000){
            printf("Key=Attack_Motion");
        }
        else if(accel_z_data - 16000 >= 10000){
            printf("Key=Defense_Motion");
        }
        else if(accel_z_data - 16000 < 1000 && abs(accel_x_data) < 1000)
        {
            printf("Key=Heal_Motion");
        }
        else{
            printf("Key=Normal_Motion");
        }

        sleep_ms(500);
    }
}