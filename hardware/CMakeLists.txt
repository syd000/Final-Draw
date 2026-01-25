cmake_minimum_required(VERSION 3.12)

include(pico_sdk_import.cmake)

project(hardware C CXX ASM)

set(CMAKE_C_STANDARD 11)
set(CMAKE_CXX_STANDARD 17)

pico_sdk_init()

add_executable(hardware
    main.cpp
    accel_i2c.cpp    
)

target_include_directories(hardware PRIVATE
    ${CMAKE_CURRENT_LIST_DIR}
)

target_link_libraries( hardware
    pico_stdlib_headers
    hardware_i2c
)

pico_enable_stdio_usb(hardware 1)
pico_enable_stdio_uart(hardware 1)

#builds uf2
pico_add_extra_outputs(hardware)