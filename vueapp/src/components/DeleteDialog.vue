<template>
    <v-dialog v-model="dialogVisible" max-width="500px" @click:outside="closeDialog">
        <v-card class="mx-auto"
                elevation="16"
                :title="title">

            <v-divider></v-divider>

            <div class="py-12 text-center">
                <v-icon class="mb-5"
                        color="red"
                        size="50">mdi-alert</v-icon>
                <div class="text-h4 font-weight-bold">確認刪除 {{name}} 此筆資料。</div>
            </div>

            <v-divider></v-divider>

            <div class="pa-4  text-end">
                <v-btn class="text-none"
                       color="primary"
                       :loading="loading"
                       min-width="92"
                       rounded
                       variant="outlined"
                       @click="deleteData">
                    確認
                </v-btn>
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
    import { ref, watch, defineProps, defineEmits } from 'vue';
    import { del, type ApiResponse } from '@/services/api';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
            default: null,
        },
        userInfoId: {
            type: Number,
            Id: 0,
        },
        deleteParameter: {
            type: Number,
            Id: 0,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Number],
    }>();

    const dialogVisible = ref(false);
    const uId = ref(0);
    const loading = ref(false);


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.deleteParameter, (newVal) => {
        uId.value = newVal != null ? newVal: 0;
    });

    const deleteData = () => {
        emit('result', uId.value);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

</script>
