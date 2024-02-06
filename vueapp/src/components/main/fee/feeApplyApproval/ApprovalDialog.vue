<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <span class="text-h8 font-weight-bold text-secondary" align-center>申請事由: {{ feeApplyApprovalForm.FeeApplyName }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text v-if="kind == 'approvalStatus'">
                <div class="font-weight-medium mt-3">審核內容：</div>
                <v-textarea v-model="feeApplyApprovalForm.ApprovalContent"
                            clear-icon="mdi-close-circle"
                            placeholder="...請填寫"
                            density="compact"
                            variant="outlined"
                            clearable>
                </v-textarea>
            </v-card-text>

            <!--審核-->
            <v-card-actions class="justify-end bg-warning px-6 py-5" v-if="kind == 'approvalStatus'">
                <v-btn color="secondary" variant="flat" size="large" @click="updateData(true)">通過</v-btn>
                <v-btn color="error" variant="flat" size="large" @click="updateData(false)">退件</v-btn>
            </v-card-actions>

            <!--撥款審核-->
            <v-card-actions class="justify-end bg-warning px-6 py-5" v-else>
                <v-btn color="secondary" variant="flat" size="large" @click="updateData(true)">撥款</v-btn>
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits } from 'vue';
    import { put, type ApiResponse } from '@/services/api';
    import { type FeeApplyApproval, type FeeApplyApprovalViewModel } from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        edit: {
            type: Object as () => FeeApplyApproval | null,
            default: null,
        },
        kind: {
            type: String,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    const kind = ref('');
    const dialogVisible = ref(false);
    const feeApplyApprovalForm = ref<FeeApplyApprovalViewModel>({
        Id: 0,
        FeeApplyName: '',
        Total: 0,
        ApprovalStatus: false,
        ApprovalDate: '',
        ApprovalContent:'',
        PaymentStatus: false,
        PaymentDate: '',
        InvoiceId: []
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            feeApplyApprovalForm.value.Id = newVal.Id;
            feeApplyApprovalForm.value.FeeApplyName = newVal.FeeApplyName;
            feeApplyApprovalForm.value.ApprovalContent = newVal.ApprovalContent;
        }
    });

    watch(() => props.kind, (newVal) => {
        if (newVal) {
            kind.value = newVal;
        }
    });

    const updateData = async (status: boolean) => {
        const url = '/api/Main/PaymentApproval';

        let data = {}; 
        if (kind.value == 'approvalStatus') {
            data = {
                Id: feeApplyApprovalForm.value.Id,
                ApprovalStatus: status,
                ApprovalContent: feeApplyApprovalForm.value.ApprovalContent
            }
        }
        else {
            data = {
                Id: feeApplyApprovalForm.value.Id,
                PaymentStatus: status,
            }
        }

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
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
