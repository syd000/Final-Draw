
#include <stdio.h>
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
        // accelerometer.update();
        // int accel_x_data = (int)accelerometer.x;
        // uint8_t data;
        // for(int i = 0; i < 64; i++){
        //     data = accelerometer.read_reg_single(i);
        //     printf("Reg 0x%02X = 0x%02X\n", i, data);
        //     sleep_ms(10);
        // }

        uint8_t who = accelerometer.read_reg_single(0x0F);
        printf("Who = 0x%02X\n", who);

        sleep_ms(500);
    }
}