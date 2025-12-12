<template>
    <v-dialog v-model="dialogVisible" max-width="500px" @click:outside="closeDialog">  
        <v-card class="mx-auto"
                elevation="16"
                :title="title">

            <v-divider></v-divider>

            <div class="py-12 text-center">
                <v-icon class="mb-5"
                        :color="iconConfig.color"
                        :icon="iconConfig.material"
                        size="112"></v-icon>
                <div class="text-h4 font-weight-bold"  :style="{ whiteSpace: 'pre-line' }">{{ message }}</div>
            </div>

            <v-divider></v-divider>

            <div class="pa-4 text-end">
                <v-btn class="text-none"
                       color="medium-emphasis"
                       min-width="92"
                       rounded
                       variant="outlined"
                       @click="closeDialog">
                    關閉
                </v-btn>
            </div>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch } from 'vue';

    interface IconConfig {
        material: string;
        color: string;
    }

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        title: {
            type: String,
            default: '',
        },
        message: {
            type: String,
            default: '',
        },
        iconConfig: {
            type: Object as () => IconConfig | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: boolean]
    }>();

    const dialogVisible = ref(false);

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
