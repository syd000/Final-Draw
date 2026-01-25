#include "accel_i2c.h"

const int ACCEL_ADDR = 0x18;
const uint8_t CTRL_REG_1 = 0x20;
const uint8_t CTRL_REG_4 = 0x23;

const uint8_t X_ACCEL = 0x28;
const uint8_t Y_ACCEL = 0x2A;
const uint8_t Z_ACCEL = 0x2C;

void accel_i2c::init(void)
{
    //init accel
    x = 0.0f;
    y = 0.0f;
    z = 0.0f;

    //init i2c
    i2c_init(i2c_default, 400 * 1000);
    gpio_set_function(PICO_DEFAULT_I2C_SDA_PIN, GPIO_FUNC_I2C);
    gpio_set_function(PICO_DEFAULT_I2C_SCL_PIN, GPIO_FUNC_I2C);
    gpio_pull_up(PICO_DEFAULT_I2C_SDA_PIN);
    gpio_pull_up(PICO_DEFAULT_I2C_SCL_PIN);

    bi_decl(bi_2pins_with_func(PICO_DEFAULT_I2C_SDA_PIN, PICO_DEFAULT_I2C_SCL_PIN, GPIO_FUNC_I2C));

    write_reg(CTRL_REG_1, 0x97);
    write_reg(CTRL_REG_4, 0x80);
}

void accel_i2c::write_reg(uint8_t reg, uint8_t val)
{
    uint8_t data[2];
    data[0] = reg;
    data[1] = val;
    i2c_write_blocking(i2c_default, ACCEL_ADDR, &reg, 2, true);
}

uint16_t accel_i2c::read_reg(uint8_t reg)
{
    uint8_t data_hi;
    uint8_t data_lo;

    //read low byte
    i2c_write_blocking(i2c_default, ACCEL_ADDR, &reg, 1, true);
    i2c_read_blocking(i2c_default, ACCEL_ADDR, &data_lo, 1, false);

    //read high byte
    reg |= 0x01;
    i2c_write_blocking(i2c_default, ACCEL_ADDR, &reg, 1, true);
    i2c_read_blocking(i2c_default, ACCEL_ADDR, &data_hi, 1, false);

    return (uint16_t)((data_hi << 8) | data_lo);
}

void accel_i2c::update(void)
{
    int16_t raw_x = read_reg(X_ACCEL);
    int16_t raw_y = read_reg(Y_ACCEL);
    int16_t raw_z = read_reg(Z_ACCEL);

    float scale = 64/0.004f;

    x = (float)(raw_x / scale);
    y = (float)(raw_y / scale);
    z = (float)(raw_z / scale);
}

