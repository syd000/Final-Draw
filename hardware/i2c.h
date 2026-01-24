#include <stdio.h>
#include <string.h>
#include "pico/stdlib.h"
#include "pico/binary_info.h"
#include "hardware/i2c.h"

const int ACCEL_ADDR = 0x18;

class i2c {
    void init(void);
    void write_reg(uint8_t reg, uint8_t val);
    uint8_t read_reg(uint8_t reg);
}