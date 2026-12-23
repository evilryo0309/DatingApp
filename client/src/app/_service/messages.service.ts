import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { Conversation, Message } from '../_models/message';

@Injectable({
  providedIn: 'root'
})
export class MessagesService {
  baseUrl = environment.apiUrl + 'messages';

  constructor(private http: HttpClient) { }

  getInbox() {
    return this.http.get<Conversation[]>(this.baseUrl);
  }

  getConversation(username: string) {
    return this.http.get<Message[]>(`${this.baseUrl}/${username}`);
  }

  send(username: string, text: string, line: string | null) {
    return this.http.post<Message>(`${this.baseUrl}/${username}`, { line, text });
  }
}
