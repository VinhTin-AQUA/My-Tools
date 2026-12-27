import { Component, effect, inject, input, output, signal, untracked } from '@angular/core';
import { FormField, form, required, submit, validate } from '@angular/forms/signals';
import { MessageService } from '@openng/optimus-ui/api';
import { ButtonModule } from '@openng/optimus-ui/button';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { WebUIResponse } from '../../../../models/webui.response';
import { WebuiService } from '../../../../services/webui-service';
import {
    SetConfigGoogleSheetPasswordManagerRequest,
    SetConfigGoogleSheetPasswordManagerResponse,
} from '../../models/password-manager-config.model';

interface SetConfigFormValue {
    oldKey: string;
    newKey: string;
    confirmNewKey: string;
    url: string;
    apiKey: string;
}

@Component({
    selector: 'app-password-manager-set-config',
    imports: [ButtonModule, FormField, InputTextModule],
    templateUrl: './password-manager-set-config.html',
    styleUrl: './password-manager-set-config.css',
})
export class PasswordManagerSetConfig {
    readonly existingKey = input<string | null>(null);
    readonly currentUrl = input<string | null>(null);
    readonly currentApiKey = input<string | null>(null);

    readonly visibleChange = output<boolean>();
    readonly configSaved = output<{ key: string; url: string; apiKey: string }>();

    private readonly messageService = inject(MessageService);
    private readonly webuiService = inject(WebuiService);

    readonly showOldKey = signal(false);
    readonly showNewKey = signal(false);
    readonly showConfirmNewKey = signal(false);
    readonly showApiKey = signal(false);
    readonly isSaving = signal(false);

    readonly value = signal<SetConfigFormValue>({
        oldKey: '',
        newKey: '',
        confirmNewKey: '',
        url: '',
        apiKey: '',
    });

    readonly configForm = form(this.value, (path) => {
        required(path.oldKey, {
            message: 'Old key is required.',
            when: () => !!this.existingKey(),
        });

        validate(path.oldKey, ({ value }) => {
            const existingKey = this.existingKey();

            if (!existingKey || !value()) {
                return undefined;
            }

            return value() === existingKey
                ? undefined
                : { kind: 'old-key-mismatch', message: 'Old key does not match.' };
        });

        required(path.newKey, { message: 'New key is required.' });

        validate(path.newKey, ({ value }) =>
            value().trim()
                ? undefined
                : { kind: 'new-key-required', message: 'New key is required.' },
        );

        required(path.confirmNewKey, { message: 'Please confirm the new key.' });

        validate(path.confirmNewKey, ({ value, valueOf }) => {
            if (!value()) {
                return undefined;
            }

            return value() === valueOf(path.newKey)
                ? undefined
                : { kind: 'new-key-mismatch', message: 'New keys do not match.' };
        });

        required(path.url, { message: 'URL is required.' });

        validate(path.url, ({ value }) =>
            value().trim() ? undefined : { kind: 'url-required', message: 'URL is required.' },
        );

        required(path.apiKey, { message: 'API key is required.' });

        validate(path.apiKey, ({ value }) =>
            value().trim()
                ? undefined
                : { kind: 'api-key-required', message: 'API key is required.' },
        );
    });

    constructor() {
        effect(() => {
            const url = this.currentUrl() ?? '';
            const apiKey = this.currentApiKey() ?? '';

            untracked(() => {
                this.value.update((current) => ({ ...current, url, apiKey }));
                this.configForm().reset();
            });
        });
    }

    protected close(): void {
        if (this.isSaving()) {
            return;
        }

        this.visibleChange.emit(false);
    }

    protected toggleOldKeyVisibility(): void {
        this.showOldKey.update((visible) => !visible);
    }

    protected toggleNewKeyVisibility(): void {
        this.setNewKeyVisibility(!this.showNewKey());
    }

    protected toggleConfirmNewKeyVisibility(): void {
        this.setNewKeyVisibility(!this.showConfirmNewKey());
    }

    private setNewKeyVisibility(visible: boolean): void {
        this.showNewKey.set(visible);
        this.showConfirmNewKey.set(visible);
    }

    protected toggleApiKeyVisibility(): void {
        this.showApiKey.update((visible) => !visible);
    }

    protected async onSubmit(event: Event): Promise<void> {
        event.preventDefault();

        if (this.isSaving()) {
            return;
        }

        await submit(this.configForm, {
            action: async () => {
                const request: SetConfigGoogleSheetPasswordManagerRequest = {
                    key: this.value().newKey,
                    url: this.value().url.trim(),
                    apiKey: this.value().apiKey.trim(),
                };

                this.isSaving.set(true);

                let response: WebUIResponse<SetConfigGoogleSheetPasswordManagerResponse>;

                try {
                    response = await this.webuiService.callJson<
                        WebUIResponse<SetConfigGoogleSheetPasswordManagerResponse>
                    >('GoogleSheetPasswordManagerConfigHandler_SetConfig', request);
                } finally {
                    this.isSaving.set(false);
                }

                if (!response.success) {
                    this.messageService.add({
                        severity: 'error',
                        summary: response.title || 'Config could not be saved',
                        detail:
                            response.description ||
                            'The password manager config could not be saved.',
                    });

                    return undefined;
                }

                this.messageService.add({
                    severity: 'success',
                    summary: 'Config saved',
                    detail: 'The password manager config was updated.',
                });

                this.configSaved.emit({
                    key: response.data?.key ?? request.key ?? '',
                    url: response.data?.url ?? request.url ?? '',
                    apiKey: response.data?.apiKey ?? request.apiKey ?? '',
                });
                this.close();

                return undefined;
            },
        });
    }
}
