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
                <v-stepper v-model="step" flat>
                    <v-stepper-header color="secondary">
                        <v-stepper-item title="用印申請內容" :value="1" color="secondary" :complete="step > 1" />
                        <v-divider></v-divider>
                        <v-stepper-item title="檔案上傳" :value="2" color="secondary" />
                    </v-stepper-header>
                    <v-divider></v-divider>
                    <v-stepper-window>
                        <v-stepper-window-item :value="1">
                            <v-form ref="stampApplyFormRef">
                                <v-container>
                                    <v-row justify="center">
                                        <v-col cols="12">
                                            <div class="font-weight-medium">發文字號</div>
                                            <v-text-field v-model="stampApplyForm.IssueNumber"
                                                          :rules="rules.required"
                                                          density="compact"
                                                          variant="outlined"
                                                          hide-details="auto"
                                                          clearable></v-text-field>
                                        </v-col>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">用印文書類別</div>
                                            <v-select v-model="stampApplyForm.DocumentTypeId"
                                                      :rules="rules.required"
                                                      :items="documentItems"
                                                      item-title="text"
                                                      item-value="value"
                                                      density="compact"
                                                      variant="outlined"
                                                      hide-details="auto">
                                            </v-select>
                                        </v-col>
                                        <v-col cols="12" v-show="stampApplyForm.DocumentTypeId == 6">
                                            <v-text-field v-model="stampApplyForm.DocumentCategoryOther"
                                                          density="compact"
                                                          variant="outlined"
                                                          hide-details="auto"
                                                          placeholder="其他用印文書說明"
                                                          clearable></v-text-field>
                                        </v-col>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">用印類別</div>
                                            <v-select v-model="stampApplyForm.StampTypeId"
                                                      :rules="rules.required"
                                                      :items="stampItems"
                                                      item-title="text"
                                                      item-value="value"
                                                      density="compact"
                                                      variant="outlined"
                                                      hide-details="auto">
                                            </v-select>
                                        </v-col>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">用印日期</div>
                                            <v-text-field v-model="stampApplyForm.StampDate"
                                                      :rules="rules.required"
                                                      density="compact"
                                                      variant="outlined"
                                                      type="date"
                                                      hide-details="auto">
                                            </v-text-field>
                                        </v-col>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">用印單位</div>
                                            <v-autocomplete v-model="stampApplyForm.CooperationUnitId"
                                                            :rules="rules.required"
                                                            :items="unitItems"
                                                            item-title="text"
                                                            item-value="value"
                                                            density="compact"
                                                            variant="outlined"
                                                            hide-details="auto"></v-autocomplete>
                                        </v-col>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">用印說明</div>
                                            <v-textarea v-model="stampApplyForm.Description"
                                                        :rules="rules.required"
                                                        placeholder="...請填寫"
                                                        clear-icon="mdi-close-circle"
                                                        density="compact"
                                                        variant="outlined"
                                                        hide-details="auto"
                                                        clearable>
                                            </v-textarea>
                                        </v-col>
                                    </v-row>
                                </v-container>
                            </v-form>
                        </v-stepper-window-item>
                        <v-stepper-window-item :value="2">
                            <v-card-item>
                                <div class="font-weight-medium">附件</div>
                                <v-file-input v-model="stampFile"
                                              placeholder="Upload your documents"
                                              label="請選擇檔案"
                                              multiple
                                              prepend-icon="mdi-paperclip">
                                    <template v-slot:selection="{ fileNames }">
                                        <template v-for="fileName in fileNames" :key="fileName">
                                            <v-chip size="small"
                                                    label
                                                    color="primary"
                                                    class="me-2">
                                                {{ fileName }}
                                            </v-chip>
                                        </template>
                                    </template>
                                </v-file-input>

                                <v-list>
                                    <v-list-item v-for="(item, index) in stampApplyFileData"
                                                 :key="item.FileName">

                                        <v-list-item-title class="ml-5">
                                            <a href="#" @click="downloadFile(item.Path, item.FileName)">
                                                {{ item.FileName }}
                                            </a>
                                        </v-list-item-title>
                                    </v-list-item>
                                </v-list>
                            </v-card-item>
                        </v-stepper-window-item>
                    </v-stepper-window>
                </v-stepper>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" class="me-auto" v-if="step > 1" @click="step--">上一步</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step < 2" @click="save" :loading="loading">下一步</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step > 1 && step < 3" @click="saveFile" :loading="loading">
                    {{stampFile.length > 0 ? '儲存' : '完成'}}
                </v-btn>
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, onMounted, watch, defineProps, defineEmits } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import {
        type StampApplyViewModel, type StampApply, type StampType, type DocumentType, type CooperationUnit,
        type FileViewModel, type StampApplyFile
    } from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => StampApplyViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => StampApply | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    };

    const step = ref(1);
    const formTitle = ref('');
    const stampApplyFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const stampApplyFileData = ref<StampApplyFile[] | null>([]);
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const stampFile = ref<File[]>([]);
    const unitItems = ref<SelectedOption[]>([]);
    const stampItems = ref<SelectedOption[]>([]);
    const documentItems = ref<SelectedOption[]>([]);
    const stampApplyForm = ref<StampApplyViewModel>({
        Id: 0,
        StampDate: '',
        IssueNumber: '',
        Description: '',
        ApprovalStatus: null,
        ApprovalContent: '',
        ApprovalDate: '',
        DocumentCategoryOther: '',
        UserInfoId: 0,
        StampTypeId: 0,
        DocumentTypeId: 0,
        CooperationUnitId: 0,
        ApprovalPersonId: 0,
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增用印紀錄";
            stampApplyForm.value = newVal;
            stampFile.value = [];
            step.value = 1;
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯用印紀錄";
            stampApplyForm.value = newVal;
            stampApplyForm.value.DocumentTypeId = newVal.DocumentTypeId ?? '請選擇用印文書類別';
            stampApplyFileData.value = newVal.StampApplyFile;
            stampFile.value = [];
            step.value = 1;
        }
    });

   
    onMounted(() => {
        getStampType();
        getDocumentType();
        getCooperationUnit();
    });

    const getStampType = async () => {
        const url = '/api/Main/StampApply/GetStampType';

        try {
            const response: ApiResponse<StampType[]> = await get<StampType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    stampItems.value = [{ text: '請選擇用印類別', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const getDocumentType = async () => {
        const url = '/api/Main/StampApply/GetDocumentType';

        try {
            const response: ApiResponse<DocumentType[]> = await get<DocumentType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    documentItems.value = [{ text: '請選擇用印文書類別', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const getCooperationUnit = async () => {
        const url = '/api/Main/CooperationUnit';

        try {
            const response: ApiResponse<CooperationUnit[]> = await get<CooperationUnit[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.UnitName,
                        value: item.Id,
                    }));
                    unitItems.value = [{ text: '請選擇用印單位', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = () => {
        if (stampApplyForm.value?.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await stampApplyFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/StampApply';
        const data = stampApplyForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                stampApplyForm.value.Id = response.Data;
                step.value++;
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
        const { valid } = await stampApplyFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/StampApply';
        const data = stampApplyForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                step.value++;
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const saveFile = async () => {
        if (stampFile.value.length === 0) {
            confirmResult(true);
        }
        else {
            loading.value = true;

            const url = '/api/Main/StampApplyFile';
            const formData: FileViewModel = {
                Id: stampApplyForm.value.Id,
                FormFilesDTO: {
                    Files: stampFile.value
                }
            };

            try {
                const response: ApiResponse<any> = await post<any>(url, formData, 'formData');
                if (response.StatusCode === 201) {
                    confirmResult(true);
                } else {
                    confirmResult(false);
                }
            } catch (error: any) {
                console.error(error.message);
                confirmResult(false);
            }

            loading.value = false;
        }
    };

    const downloadFile = async (Path: string, FileName: string) => {
        const url = '/api/Main/StampApplyFile';
        const param = { FilePath: Path };


        try {
            const response: ApiResponse<any> = await get<any>(url, param, 'blob');
            if (response instanceof Blob) {
                const _url = window.URL.createObjectURL(response);

                const link = document.createElement('a');
                link.href = _url;
                link.setAttribute('download', FileName);
                document.body.appendChild(link);
                link.click();
            } else {
                console.error('查無檔案');
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
