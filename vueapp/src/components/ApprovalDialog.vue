<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ title }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text v-if="kind == 'approvalStatus'">
                <div class="font-weight-medium mt-3">審核內容：</div>
                <v-textarea v-model="content"
                            clear-icon="mdi-close-circle"
                            placeholder="...請填寫"
                            density="compact"
                            variant="outlined"
                            clearable>
                </v-textarea>
            </v-card-text>

            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" size="large" @click="updateData(true)">{{ props.kind == 'approvalStatus' ? '通過' : '撥款' }}</v-btn>
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog" v-if="kind == 'paymentStatus' || kind == 'takeApprovalStatus'">關閉</v-btn>
                <v-btn color="error" variant="flat" size="large" @click="updateData(false)" v-if="props.func == 'StampApply'">不通過</v-btn>
                <v-btn color="error" variant="flat" size="large" @click="updateData(false)" v-if="props.kind == 'approvalStatus'">退件</v-btn>
                <v-btn color="error" variant="flat" size="large" @click="updateData(false)" v-if="props.kind == 'takeApprovalStatus'">通過</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { put, type ApiResponse } from '@/services/api';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        title: {
            type: String,
            default: '',
        },
        content: {
            type: String,
            default: '',
        },
        kind: {
            type: String,
            default: '',
        },
        func: {
            type: String,
            default: '',
        },
        param: {
            type: Number,
            default: 0,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();


    const content = ref('');
    const isFail = ref('');
    const url = ref('');
    const dialogVisible = ref(false);



    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.content, (newVal) => {
        content.value = newVal;
    });

    watch(() => props.func, (newVal) => {
        if (newVal == 'StampApply') {
            url.value = '/api/Main/StampApply/GetApproval';
        }
        else if (newVal == 'FeeApply') {
            url.value = '/api/Main/FeeApplyApproval';
        }
        else {
            url.value = '/api/Main/TakeLeave/Approval';
        }
    });

    const updateData = async (status: boolean) => {
        const _url = url.value;

        let data = {};
        if (props.kind == 'approvalStatus') {
            data = {
                Id: props.param,
                ApprovalStatus: status,
                ApprovalContent: content.value,
                PaymentStatus: null,
            }
        }
        else if (props.kind == 'paymentStatus') {
            data = {
                Id: props.param,
                PaymentStatus: status
            }
        }
        else {
            data = {
                Id: props.param,
                ApprovalStatus: status,
                ApprovalContent: content.value
            }
        }

        try {
            const response: ApiResponse<any> = await put<any>(_url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };
</script>
