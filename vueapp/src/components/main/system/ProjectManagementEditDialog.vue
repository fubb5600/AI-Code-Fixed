<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-form ref="projectManagementFormRef">
                    <v-container>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-medium">專案名稱</div>
                                <v-text-field v-model="projectManagementForm.ProjectName"
                                              :rules="rules.required"
                                              placeholder="請填寫地點"
                                              density="compact"
                                              variant="outlined"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div class="font-weight-medium">備註</div>
                                <v-text-field v-model="projectManagementForm.Memo"
                                              placeholder="請填寫備註"
                                              density="compact"
                                              variant="outlined"
                                              clearable>
                                </v-text-field>
                            </v-col>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" size="large" :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch,defineProps, defineEmits } from 'vue';
    import { post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type ProjectManagementViewModel, type ProjectManagement} from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add:{
            type: Object as () => ProjectManagementViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => ProjectManagement | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    const formTitle = ref('');
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const projectManagementFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const projectManagementForm = ref<ProjectManagementViewModel>({
        Id: 0,
        ProjectName: '',
        Memo: '',
        UserInfoId:0
    });



    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增專案名稱";
            projectManagementForm.value = newVal;
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯專案名稱";
            projectManagementForm.value = newVal;
        }
    });

    const save = () => {
        if (projectManagementForm.value.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await projectManagementFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/ProjectManagement';
        const data = projectManagementForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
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

        loading.value = false;
    };

    const updateData = async () => {
        const { valid } = await projectManagementFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/ProjectManagement';
        const data = projectManagementForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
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

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>


