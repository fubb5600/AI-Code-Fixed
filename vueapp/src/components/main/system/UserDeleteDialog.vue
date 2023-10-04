<template>
    <v-dialog v-model="dialogVisible" max-width="500px" persistent>
        <v-card class="mx-auto" elevation="8" rounded="lg">
            <v-container>
                <v-row>
                    <v-card-title class="text-h5">
                        確認刪除使用者 ?
                    </v-card-title>
                </v-row>
                <v-row class="justify-end">
                    <v-btn class="me-3" variant="flat" :loading="loading" @click="deleteData">確認</v-btn>
                    <v-btn class="me-3" variant="outlined" @click="closeDialog">關閉</v-btn>
                </v-row>
            </v-container>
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
        userInfoID: {
            type: Number,
            default: 0,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    const dialogVisible = ref(false);
    const loading = ref(false);
    const userID = ref(0);

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.userInfoID, (newVal) => {
            userID.value = newVal;  
     });


    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    const deleteData = async () => {
        loading.value = true;

        const url = '/api/Main/UserInfo';
        const data = { UserInfoID: userID.value };

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };
</script>
