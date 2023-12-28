<template>
    <div class="picker-main">
        <div class="text-subtitle-1 text-medium-emphasis mt-0">
            顏色選擇器</div>
            <div class="color-picker">
                <div class="color" v-for="(theme, index) in colors" :key="index" @click="selectColor(theme)"
                     v-bind:class="{ selected: color === theme, [theme]: theme }"></div>
            </div>
        </div>
</template>

<script setup lang="ts">
    import { ref, defineProps, defineEmits } from 'vue';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        color: {
            type: String,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'colorPicked': [val: string],
    }>();

    const colors = ref(['red', 'green', 'blue', 'orange']);

    const selectColor = (color: string) => {
        emit('colorPicked', color);
    };

</script>


<style scoped>
    .picker-main {
        width: 55%;
    }

    .header {
        font-size: 14px;
        text-transform: uppercase;
        color:gray;
        letter-spacing: 0.5px;
        margin: 0 0 6px;
        text-align: left;
    }

    .color-picker {
        display: flex;
        justify-content: space-around;
    }

        .color-picker > .color {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            border: 1.5px solid whitesmoke;
            cursor: pointer;
        }

    .color.selected {
        box-shadow: 0 2px 3px 1px rgba(0, 0, 0, 0.2);
        border: 3px solid rgba(0, 0, 0, 0.4);
    }

    .color.red {
        background: #E53935;
    }

    .color.blue {
        background: #01579B;
    }

    .color.orange {
        background: #FF5722;
    }

    .color.green {
        background: #009688;
    }
</style>
