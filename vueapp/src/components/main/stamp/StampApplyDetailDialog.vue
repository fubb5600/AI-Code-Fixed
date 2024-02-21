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
                <v-container>
                    <v-row no-gutters>
                        <v-col cols="12">
                            <div class="font-weight-medium">發文字號</div>
                            <v-text-field v-model="stampApplyForm.IssueNumber"
                                          density="compact"
                                          variant="outlined"
                                          readonly></v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">用印文書類別</div>
                            <v-select v-model="stampApplyForm.DocumentTypeId"
                                      :items="documentItems"
                                      item-title="text"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined"
                                      readonly>
                            </v-select>
                        </v-col>
                        <v-col cols="12" v-show="stampApplyForm.DocumentTypeId == '其他'">
                            <v-text-field v-model="stampApplyForm.DocumentCategoryOther"
                                          density="compact"
                                          variant="outlined"
                                          placeholder="其他用印文書說明"
                                          readonly></v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">用印類別</div>
                            <v-select v-model="stampApplyForm.StampTypeId"
                                      :items="stampItems"
                                      item-title="text"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined"
                                      readonly>
                            </v-select>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">用印日期</div>
                            <v-text-field v-model="stampApplyForm.StampDate"
                                          density="compact"
                                          variant="outlined"
                                          readonly>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">用印單位</div>
                            <v-autocomplete v-model="stampApplyForm.CooperationUnitId"
                                            :items="unitItems"
                                            item-title="text"
                                            item-value="value"
                                            density="compact"
                                            variant="outlined"
                                            readonly></v-autocomplete>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">用印說明</div>
                            <v-textarea v-model="stampApplyForm.Description"
                                        density="compact"
                                        variant="outlined"
                                        readonly>
                            </v-textarea>
                        </v-col>
                    </v-row>
                </v-container>


                <v-list>
                    <span class="ml-4">附件 :</span>
                    <v-list-item v-for="(item, index) in stampApplyFileData"
                                 :key="item.FileName">

                        <v-list-item-title class="ml-5">
                            <a href="#" @click="downloadFile(item.Path, item.FileName)">
                                {{ item.FileName }}
                            </a>
                        </v-list-item-title>
                    </v-list-item>
                </v-list>

            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, onMounted, watch, defineProps, defineEmits } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type StampApplyViewModel, type StampApply, type StampType, type DocumentType, type CooperationUnit, type StampApplyFile } from '@/types/apiInterface';
    import { formatDateToString } from '../../../utils/momentUtils';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        detail: {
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

    const stampApplyFileData = ref<StampApplyFile[] | null>([]);
    const stampItems = ref<SelectedOption[]>([]);
    const documentItems = ref<SelectedOption[]>([]);
    const unitItems = ref<SelectedOption[]>([]);
    const formTitle = ref('');
    const dialogVisible = ref(false);
    const stampApplyForm = ref<StampApplyViewModel>({
        Id: 0,
        StampDate: '',
        Description: '',
        IssueNumber: '',
        ApprovalStatus: null,
        ApprovalContent: '',
        ApprovalDate: '',
        DocumentCategoryOther: '',
        UserInfoId: 0,
        StampTypeId: 0,
        DocumentTypeId: 0,
        CooperationUnitId: 0,
        ApprovalPersonId: 0
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.detail, (newVal) => {
        if (newVal) {
            formTitle.value = "檢視用印紀錄";
            stampApplyForm.value = newVal;
            stampApplyForm.value.StampDate = formatDateToString(newVal.StampDate, { pattern: 'YYYY-MM-DD' });
            stampApplyFileData.value = newVal.StampApplyFile;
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
            }
        } catch (error: any) {
            console.error(error.message);
        }
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
