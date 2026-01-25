#include <stdio.h>
#include <string.h>
#include "pico/stdlib.h"
#include "pico/binary_info.h"
#include "hardware/i2c.h"

class accel_i2c {
    public: 
        float x, y, z;

    public: 
        void init(void);
        void write_reg(uint8_t reg, uint8_t val);
        uint16_t read_reg(uint8_t reg);
        uint8_t read_reg_single(uint8_t reg);
        void update(void);
};