#include "12c.h"

bool i2c::init(void)
{
    
}

void i2c::write_reg(uint8_t reg, uint8_t val)
{
    uint8_t data[2];
    data[0] = reg;
    data[1] = val;
    i2c_write_blocking(i2c_default, A)
}

void i2c::read_reg(uint8_t reg)
{

}

